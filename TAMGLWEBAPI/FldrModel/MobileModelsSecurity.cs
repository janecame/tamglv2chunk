using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TAMGLWebAPI.FldrModel
{
    public class ViewtblGroup
    {
        public string GroupCode { get; set; }
        public string GroupName { get; set; }
    }

    public class ViewtblUser
    {
        public string UserCode { get; set; }
        public string UserName { get; set; }
        public string GroupCode { get; set; }
    }

    public class ViewtblPermission
    {
        public string ObjectName { get; set; }
    }

    public class ViewtblObjects
    {
        public string ObjectName { get; set; }
    }

    public class ViewtblDetailsUser
    {
        public string UserCode { get; set; }
        public string GroupCode { get; set; }
        public string CNCode { get; set; }
        public string CompleteName { get; set; }
    }

    public class ViewtblSalesman
    {
        public string SMCode { get; set; }
        public string SMDesc { get; set; }
        public string CompleteName { get; set; }
        public string CNCode { get; set; }
        public string WHCode { get; set; }
        public string MWHCode { get; set; }
        public bool Active { get; set; }
    }

    public class ViewAppKey
    {
        public string? Field1 { get; set; }
    }

    public class ModeltblFieldNo
    {
        public string? Field1 { get; set; }
        public string AppKey { get; set; }
        public DateTime ActivityDate { get; set; }
        public bool Approved { get; set; }
        public string? Remarks { get; set; }
        public bool Active { get; set; }
    }

    public class MdlSecurityDate 
    {
       public DateTime BeginDate { get; set; }
       public DateTime EndDate { get; set; }
    }
}
