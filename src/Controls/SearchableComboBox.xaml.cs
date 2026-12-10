using System;
using System.Collections;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;

namespace DentalClinicWPF.Controls
{
    public partial class SearchableComboBox : UserControl
    {
        public static readonly DependencyProperty ItemsSourceProperty =
            DependencyProperty.Register("ItemsSource", typeof(IEnumerable), typeof(SearchableComboBox), new PropertyMetadata(null, OnItemsSourceChanged));

        public static readonly DependencyProperty SelectedItemProperty =
            DependencyProperty.Register("SelectedItem", typeof(object), typeof(SearchableComboBox), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        public static readonly DependencyProperty DisplayMemberPathProperty =
            DependencyProperty.Register("DisplayMemberPath", typeof(string), typeof(SearchableComboBox), new PropertyMetadata(null));

        public IEnumerable ItemsSource
        {
            get { return (IEnumerable)GetValue(ItemsSourceProperty); }
            set { SetValue(ItemsSourceProperty, value); }
        }

        public object SelectedItem
        {
            get { return GetValue(SelectedItemProperty); }
            set { SetValue(SelectedItemProperty, value); }
        }

        public string DisplayMemberPath
        {
            get { return (string)GetValue(DisplayMemberPathProperty); }
            set { SetValue(DisplayMemberPathProperty, value); }
        }

        public SearchableComboBox()
        {
            InitializeComponent();
            InnerComboBox.SelectionChanged += (s, e) => {
                if (InnerComboBox.SelectedItem != null) {
                    SelectedItem = InnerComboBox.SelectedItem;
                }
            };
        }

        private static void OnItemsSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (SearchableComboBox)d;
            control.InnerComboBox.ItemsSource = e.NewValue as IEnumerable;
        }

        private void InnerComboBox_KeyUp(object sender, KeyEventArgs e)
        {
            if (ItemsSource == null) return;
            var view = CollectionViewSource.GetDefaultView(ItemsSource);
            if (view == null) return;

            if (string.IsNullOrWhiteSpace(InnerComboBox.Text))
            {
                view.Filter = null;
            }
            else
            {
                view.Filter = (item) =>
                {
                    if (item == null) return false;
                    string textToSearch = "";
                    if (!string.IsNullOrEmpty(DisplayMemberPath))
                    {
                        var prop = item.GetType().GetProperty(DisplayMemberPath);
                        if (prop != null) textToSearch = prop.GetValue(item)?.ToString() ?? "";
                    }
                    else
                    {
                        textToSearch = item.ToString();
                    }
                    return textToSearch.IndexOf(InnerComboBox.Text, StringComparison.OrdinalIgnoreCase) >= 0;
                };
            }
            view.Refresh();
            
            // Si el usuario presiona Enter y solo hay 1 resultado, se selecciona automáticamente
            if (e.Key == Key.Enter)
            {
                var list = view.Cast<object>().ToList();
                if (list.Count == 1)
                {
                    InnerComboBox.SelectedItem = list[0];
                }
            }
        }
    }
}
