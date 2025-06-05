using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCCK_Vision
{
    public class WebServer
    {
        private ServiceReference1.WebServiceSoapClient service = new ServiceReference1.WebServiceSoapClient();
        public string Upload(string UnitSerialNumber, string StageCode, string ComponentSerialNumber, bool Assembly, string CheckUsedCategory, string Line, string Workstation, string UserID)
        {
            return service.UploadUSNItemWithBarcodeValidation(UnitSerialNumber, StageCode, ComponentSerialNumber, Assembly, CheckUsedCategory, Line, Workstation, UserID);
        }
        public string Complete(string UnitSerialNumber, string Line, string StageCode, string StationName, string EmployeeID, bool Pass, string[] TrnDatas)
        {
            return service.Complete(UnitSerialNumber, Line, StageCode, StationName, EmployeeID, Pass, TrnDatas);
        }
        public string Upload(string UnitSerialNumber, string StageCode, string Category, string ComponentSerialNumber, int Sequence, int CheckUsed)
        {
            return service.UploadUSNItem(UnitSerialNumber, StageCode, Category, ComponentSerialNumber, Sequence, CheckUsed);
        }
        public string CheckRoute(string UnitSerialNumber, string StageCode)
        {
            return service.CheckRoute(UnitSerialNumber,  StageCode);
        }
        public System.Data.DataSet GetDynamicData(string DynQueryID, string CriteriaName, string CriteriaValue)
        {
            return service.GetDynamicData(DynQueryID, CriteriaName, CriteriaValue);
        }

        public string DynamicDBFunction(string FunctionName, string Stage, ServiceReference1.clsDynamicParameter[] DynamicParameters)
        {
            return service.DynamicDBFunction(FunctionName, Stage, DynamicParameters);
        }
    }
}
