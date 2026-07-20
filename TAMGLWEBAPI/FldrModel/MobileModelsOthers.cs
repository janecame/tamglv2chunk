using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TAMGLWebAPI.FldrModel
{
    public class ViewtblCompany
    {
        public string Company { get; set; }
        public string Address { get; set; }
        public string TIN { get; set; }
    }

    public class ViewtblCompanyName
    {
        public string CNCode { get; set; }
        public string CName { get; set; }
        public string CAddress { get; set; }
    }

    public class ClsViewDescripancy
    {
        public double IB { get; set; }
        public double Piece { get; set; }
        public string StockDesc { get; set; }
        public string StockCode { get; set; }
        public string CatDesc { get; set; }
        public double CSAmt { get; set; }
        public double ActualQty { get; set; }
        public double RecordQty { get; set; }
        public double OverQty { get; set; }
        public double ShortQty { get; set; }
        public double RecordAmt { get; set; }
        public double ActualAmt { get; set; }
        public double DescripancyAmt { get; set; }
    }
    //public class ClsModelCompany
    //{
    //    public string Company { get; set; }
    //    public string Address { get; set; }
    //}
}
