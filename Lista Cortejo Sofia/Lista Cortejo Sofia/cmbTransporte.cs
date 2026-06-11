using System.Collections.Generic;

namespace WindowsFormsApp1
{
    internal class cmbTransporte
    {
        internal static readonly Transporte SelectedItem;

        public static List<Transporte> DataSource { get; internal set; }
        public static string DisplayMember { get; internal set; }
    }
}