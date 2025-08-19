using BC.Reports.Core.Attributes;
using BC.Reports.Core.Builders;
using Reports.Application.CRM.Params;
using Reports.Domain.CRM.Contracts.Infra;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reports.Application.CRM
{
    [ReportLayout(Definition = @"CRM.Layout.CRMContactReport.cshtml")]
    public class CRMContactReport : LocalReport<CRMPersonReportParam>
    {
        private readonly ICRMReader _reader;
        public CRMContactReport(ICRMReader reader) {

            _reader = reader;
        }

    
    public override async Task PrepareDataAsync() {

            var data = await _reader.GetContactsByPriorityAsync(Parameter.typePriority);

            AddDataSource("CRM CONTACTO POR FILTRO",data);
            AddLayoutParameter("TITle", Parameter.Title);



        }
    }
}
