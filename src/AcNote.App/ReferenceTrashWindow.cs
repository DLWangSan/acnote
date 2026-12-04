using System.Windows;
using System.Windows.Controls;
using AcNote.Core;

namespace AcNote.App;

public sealed class ReferenceTrashWindow : Window
{
    public ReferenceTrashWindow(LibraryStore store)
    {
        Title = "文献回收站"; Width = 800; Height = 480; MinWidth = 580; MinHeight = 320;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        var root = new DockPanel { Margin = new Thickness(16) };
        var hint = new TextBlock { Text = "恢复文献会保留原记录 ID，Word 中的引用可在更新后继续使用。旧版本已彻底删除的记录不会出现在这里。", TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 12) };
        DockPanel.SetDock(hint, Dock.Top); root.Children.Add(hint);
        var list = new DataGrid { AutoGenerateColumns = false, IsReadOnly = true, SelectionMode = DataGridSelectionMode.Extended, CanUserAddRows = false };
        foreach (var (label, property) in new[] { ("题名", "Title"), ("作者", "Authors"), ("年份", "Year"), ("删除时间", "DeletedTime") })
            list.Columns.Add(new DataGridTextColumn { Header = label, Binding = new System.Windows.Data.Binding(property), Width = property == "Title" ? new DataGridLength(1, DataGridLengthUnitType.Star) : DataGridLength.Auto });
        var restore = new Button { Content = "恢复选中文献", HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 12, 0, 0), MinWidth = 120 };
        DockPanel.SetDock(restore, Dock.Bottom); root.Children.Add(restore);
        restore.Click += (_, _) =>
        {
            foreach (var item in list.SelectedItems.OfType<DeletedReference>().ToArray()) store.Restore(item.Id);
            list.ItemsSource = store.ListDeleted();
        };
        list.ItemsSource = store.ListDeleted(); root.Children.Add(list); Content = root;
    }
}
