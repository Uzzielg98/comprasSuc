using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace ComprasPlaza.App_Code
{
    class SortBL
    {
    }

    public class SortableBindingList<T> : BindingList<T>
    {
        private bool isSorted;
        private ListSortDirection sortDirection;
        private PropertyDescriptor sortProperty;

        public SortableBindingList() : base() { }

        public SortableBindingList(IList<T> list) : base(list) { }

        protected override bool SupportsSortingCore
        {
            get { return true; }
        }

        protected override bool IsSortedCore
        {
            get { return isSorted; }
        }

        protected override ListSortDirection SortDirectionCore
        {
            get { return sortDirection; }
        }

        protected override PropertyDescriptor SortPropertyCore
        {
            get { return sortProperty; }
        }

        protected override void ApplySortCore(PropertyDescriptor prop, ListSortDirection direction)
        {
            List<T> items = this.Items as List<T>;

            if (items != null)
            {
                PropertyComparer<T> pc = new PropertyComparer<T>(prop, direction);
                items.Sort(pc);
                isSorted = true;
                sortDirection = direction;
                sortProperty = prop;
            }
            else
            {
                isSorted = false;
            }

            this.OnListChanged(new ListChangedEventArgs(ListChangedType.Reset, -1));
        }

        protected override void RemoveSortCore()
        {
            isSorted = false;
        }
    }

    public class PropertyComparer<T> : IComparer<T>
    {
        private PropertyDescriptor prop;
        private ListSortDirection direction;

        public PropertyComparer(PropertyDescriptor prop, ListSortDirection direction)
        {
            this.prop = prop;
            this.direction = direction;
        }

        public int Compare(T x, T y)
        {
            object xValue = prop.GetValue(x);
            object yValue = prop.GetValue(y);

            int result;

            if (xValue == null)
                result = (yValue == null) ? 0 : -1;
            else if (yValue == null)
                result = 1;
            else
                result = Comparer<object>.Default.Compare(xValue, yValue);

            if (direction == ListSortDirection.Descending)
                result = -result;

            return result;
        }
    }
}
