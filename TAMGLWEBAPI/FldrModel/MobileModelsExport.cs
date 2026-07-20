using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TAMGLWebAPI.FldrModel
{


    public class ClsModelsPostTotblSO1
    {
        public string FldGuid { get; set; }
        public string DocNum { get; set; }
        public DateTime OrderDate { get; set; }
        public string PONum { get; set; }
        public string ControlNo { get; set; }
        public string CustName { get; set; }
        public DateTime UploadDate { get; set; }
        public Double TotalAmt { get; set; }
        public int NoItemOrdered { get; set; }
        public string SMCode { get; set; }
        public string SMDesc { get; set; }
        public bool Finalized { get; set; }
        public string OrderTime { get; set; }
        public string Remarks { get; set; }
        public List<ClsViewtblSO2> SoTwoAll { get; set; }
    }

    public class ClsViewtblSO2   //--------------NEW
    {
        public string FldGuid { get; set; }
        public string StockNumber { get; set; }
        public string StockDesc { get; set; }
        public int QtyCS { get; set; }
        public int QtyIB { get; set; }
        public int QtyPC { get; set; }
        public double SellingPrice { get; set; }
        public double D1 { get; set; }
        public double D2 { get; set; }
        public double D3 { get; set; }
        public double DPeso { get; set; }
        public double Total { get; set; }
        public double TotalCost { get; set; }
    }
















    public class ClsModelsPostTotblSO2
    {
        public string FldGuid { get; set; }
        public string StockNumber { get; set; }
        public string StockDesc { get; set; }
        public int QtyCS { get; set; }
        public int QtyIB { get; set; }
        public int QtyPC { get; set; }
        public double SellingPrice { get; set; }
        public double D1 { get; set; }
        public double D2 { get; set; }
        public double D3 { get; set; }
        public double DPeso { get; set; }
        public double Total { get; set; }
    }

    public class ClsModelsFinalize
    {
        public string SMCode { get; set; }
        public string FldGuid { get; set; }
    }
    public class ClsModelsPostTotblCS1
    {
        public string FldGuid { get; set; }
        public string DocNum { get; set; }
        public DateTime OrderDate { get; set; }
        public string Reference { get; set; }
        public string ControlNo { get; set; }
        public string CustName { get; set; }
        public DateTime UploadDate { get; set; }
        public Double TotalAmt { get; set; }
        public int NoItemOrdered { get; set; }
        public string SMCode { get; set; }
        public string SMDesc { get; set; }
        public bool Finalized { get; set; }
        public string OrderTime { get; set; }
        public string WHCode { get; set; }
        public string Remarks { get; set; }
        public List<ClsViewtblCS2> CsTwoAll { get; set; }
    }
    public class ClsViewtblCS2
    {
        public string FldGuid { get; set; }
        public string StockNumber { get; set; }
        public string StockDesc { get; set; }
        public int QtyCS { get; set; }
        public int QtyIB { get; set; }
        public int QtyPC { get; set; }
        public double SellingPrice { get; set; }
        public double D1 { get; set; }
        public double D2 { get; set; }
        public double D3 { get; set; }
        public double DPeso { get; set; }
        public double Total { get; set; }
        public double TotalCost { get; set; }
	}
    public class ClsModelsPostTotblCS2
    {
        public string FldGuid { get; set; }
        public string StockNumber { get; set; }
        public string StockDesc { get; set; }
        public int QtyCS { get; set; }
        public int QtyIB { get; set; }
        public int QtyPC { get; set; }
        public double SellingPrice { get; set; }
        public double D1 { get; set; }
        public double D2 { get; set; }
        public double D3 { get; set; }
        public double DPeso { get; set; }
        public double Total { get; set; }
    }
    public class ClsModelsPostTotblOR1
    {
        public string FldGuid { get; set; }
        public string DocNum { get; set; }
        public string Reference { get; set; }
        public string ControlNo { get; set; }
        public string CustName { get; set; }
        public DateTime CollectDate { get; set; }
        public DateTime CheckDate { get; set; }
        public DateTime UploadDate { get; set; }
        public string CheckNo { get; set; }
        public double CAmount { get; set; }
        public double TotalDisct { get; set; }
        public string SMCode { get; set; }
        public string SMDesc { get; set; }
        public string DDesc { get; set; }
        public bool Finalized { get; set; }
        public string Remarks { get; set; }
        public bool CheckPayment { get; set; }
        public List<ClsViewReceivableList3> OrAll { get; set; }
    }
    public class ClsViewReceivableList3
    {
        public string FldGuid { get; set; }
        public string Refer { get; set; }
        public double Payment { get; set; }
    }

    public class ClsModelsPostTotblOR3
    {
        public string FldGuid { get; set; }
        public string Refer { get; set; }
        public double Payment { get; set; }
    }
}