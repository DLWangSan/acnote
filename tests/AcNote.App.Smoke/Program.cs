using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using AcNote.App;
using AcNote.Core;
internal static class Program
{
 [STAThread] static void Main(string[] args)
 {
  var app = new App(); app.InitializeComponent();
  if (args.Contains("--word-anchors")) { WordAnchorChecks.Run(); app.Shutdown(); return; }
  var folder = Path.Combine(Path.GetTempPath(), "acnote-selection-" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(folder);
  var store = new LibraryStore(Path.Combine(folder, "test.acnote"));
  foreach (var (id,title) in new[]{("a","alpha"),("b","beta"),("c","gamma")}) store.Save(new ReferenceItem { Id=id, Title=title, Year="2024" });
  var session = new Session(store, StyleCatalog.Load(Path.Combine(AppContext.BaseDirectory, "styles")), Path.Combine(folder,"test.acnote"));
  var window = new MainWindow(session);
  void Call(string name,params object?[] args) => typeof(MainWindow).GetMethod(name,BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance)!.Invoke(window,args);
  var filter = (TextBox)window.FindName("FilterBox"); var list=(DataGrid)window.FindName("ReferenceList");
  void Search(string text) {filter.Text=text;Call("Reload",null,false);}
  void Check(bool pass,string message){if(!pass)throw new Exception(message);Console.WriteLine("PASS: "+message);}
  Call("DeselectAllReferences_Click",window,new RoutedEventArgs());
  Search("alpha");list.SelectedItem=list.Items[0];Check(window.SelectedIds.SequenceEqual(new[]{"a"}),"select first search result");
  Search("beta");Check(window.SelectedIds.SequenceEqual(new[]{"a"}) && list.SelectedItems.Count==0,"search preserves hidden selection without auto-selecting result");
  list.SelectedItem=list.Items[0];Check(window.SelectedIds.ToHashSet().SetEquals(new[]{"a","b"}),"combine selections across searches");
  Call("ClearSearch_Click",window,new RoutedEventArgs());Call("Reload",null,false);Check(filter.Text=="" && list.SelectedItems.Count==2,"clear search button restores visible checks and retains selection");
  Search("nothing");Check(window.SelectedIds.Count==2 && ((TextBlock)window.FindName("SelectionText")).Text.Contains("2 条在当前筛选外"),"empty result preserves selection and shows hidden count");
  Call("DeselectAllReferences_Click",window,new RoutedEventArgs());Search("");Check(window.SelectedIds.Count==0 && list.SelectedItems.Count==0,"cancel all clears hidden selection and stays clear after refresh");
  Search("alpha");Call("SelectAllReferences_Click",window,new RoutedEventArgs());Search("beta");Call("SelectAllReferences_Click",window,new RoutedEventArgs());Check(window.SelectedIds.ToHashSet().SetEquals(new[]{"a","b"}),"select all adds only current results and retains previous search");
  var picker = new PickerWindow(session,selectedIds:new[]{"a"});
  var root=(DockPanel)picker.Content;var searchBar=root.Children.OfType<DockPanel>().Single();var search=searchBar.Children.OfType<TextBox>().Single();
  var picks=(ListBox)typeof(PickerWindow).GetField("_list",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(picker)!;
  search.Text="beta";picks.SelectedItem=picks.Items.Cast<object>().Single();
  Check(picker.SelectedIds.ToHashSet().SetEquals(new[]{"a","b"}),"plugin picker combines searches");
  searchBar.Children.OfType<Button>().Single().RaiseEvent(new RoutedEventArgs(Button.ClickEvent));Check(search.Text=="" && picks.SelectedItems.Count==2,"plugin clear search button retains checks");
  var clear=root.Children.OfType<StackPanel>().SelectMany(p=>p.Children.OfType<Button>()).Single(b=>Equals(b.Content,"取消全选"));
  clear.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));Check(picker.SelectedIds.Count==0,"plugin picker clears all selections");
  Check(store.Count()==3 && store.Find("a")!.Title=="alpha","searching and selecting preserve reference metadata");
  var jmmm=session.Catalog.Get("elsevier-jmmm");
  var styleEditor=new StyleEditorWindow(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"styles","elsevier-jmmm.style")),jmmm);
  var authorOrder=(ComboBox)typeof(StyleEditorWindow).GetField("_nameOrder",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(styleEditor)!;
  var jsonEditor=(TextBox)typeof(StyleEditorWindow).GetField("_editor",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(styleEditor)!;
  Check(authorOrder.SelectedIndex==1,"style editor loads given-first name order");
  authorOrder.SelectedIndex=0;
  using(var parsed=System.Text.Json.JsonDocument.Parse(jsonEditor.Text)) Check(parsed.RootElement.GetProperty("etAl").GetProperty("nameOrder").GetString()=="family-first","name order choice writes only style JSON");
  authorOrder.SelectedIndex=1;
  using(var parsed=System.Text.Json.JsonDocument.Parse(jsonEditor.Text)) Check(parsed.RootElement.GetProperty("etAl").GetProperty("initialsUsePeriods").GetBoolean(),"changing name order preserves initials punctuation");
  Search("alpha");list.SelectedItem=list.Items[0];
  var extra=typeof(MainWindow).GetField("_extraFields",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(window)!;
  var boxes=(Dictionary<string,TextBox>)extra.GetType().GetField("_boxes",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(extra)!;
  Check(boxes.ContainsKey("container-title-short"),"journal abbreviation is editable even under another style");
  boxes["container-title-short"].Text="J. Mater. Res. Technol.";
  Call("SaveShown");
  Check(store.Find("a")!.Extra["container-title-short"]=="J. Mater. Res. Technol.","manual journal abbreviation persists in library independently");
  styleEditor.Close();
  picker.Close();window.Close();app.Shutdown();
  Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools(); Directory.Delete(folder, true);
 }
}
