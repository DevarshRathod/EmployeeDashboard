using EmployeeDashboard.Application.Queries.GetDepartmentSummary;
using EmployeeDashboard.Application.Queries.GetEmployeesPaged;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;

namespace EmployeeDashboard.Api.Controllers
{
    [ApiController]
    [Route("api/dashboard")]
    public class DashboardController(IMediator mediator) : ControllerBase
    {

        #region Member Variables

        private readonly IMediator _mediator = mediator;

        #endregion

        #region Get Departments

        // Department summary (Donut + Summary Grid)
        [HttpGet("departments")]
        public async Task<IActionResult> GetDepartmentSummary()
        {
            var result = await _mediator.Send(new GetDepartmentSummaryQuery());
            return Ok(result);
        }

        #endregion

        #region Get Employees (Server Side Pagination)

        // Employee drill-down grid
        [HttpGet("employees")]
        public async Task<IActionResult> GetEmployees([FromQuery] int departmentId, [FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? search = null, [FromQuery] string? sortColumn = null, [FromQuery] string? sortDirection = null)
        {
            var query = new GetEmployeesPagedQuery(
                departmentId,
                page,
                pageSize,
                search,
                sortColumn,
                sortDirection
            );

            var result = await _mediator.Send(query);
            return Ok(result);
        }

        #endregion

        #region Export

        #region Excel

        [HttpGet("employees/export/excel")]
        public async Task<IActionResult> ExportEmployeesExcel(int departmentId, int page, int pageSize)
        {
            var query = new GetEmployeesPagedQuery(
                departmentId,
                page,
                pageSize,
                null,
                null,
                null
            );

            var result = await _mediator.Send(query);

            using var workbook = new ClosedXML.Excel.XLWorkbook();
            var sheet = workbook.Worksheets.Add("Employees");

            sheet.Cell(1, 1).Value = "First Name";
            sheet.Cell(1, 2).Value = "Last Name";
            sheet.Cell(1, 3).Value = "Email";
            sheet.Cell(1, 4).Value = "Hire Date";
            sheet.Cell(1, 5).Value = "Salary";

            int row = 2;
            foreach (var e in result.Items)
            {
                sheet.Cell(row, 1).Value = e.FirstName;
                sheet.Cell(row, 2).Value = e.LastName;
                sheet.Cell(row, 3).Value = e.Email;
                sheet.Cell(row, 4).Value = e.HireDate;
                sheet.Cell(row, 5).Value = e.Salary;
                row++;
            }

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            stream.Position = 0;

            return File(
                stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "Employees.xlsx"
            );
        }

        #endregion

        #region PDF
        static IContainer HeaderCell(IContainer container)
        {
            return container
                .Padding(6)
                .Background("#E5E7EB")
                .AlignMiddle();
        }

        static IContainer RowCell(IContainer container)
        {
            return container
                .Padding(6)
                .BorderBottom(1)
                .BorderColor("#E5E7EB")
                .AlignMiddle();
        }


        [HttpGet("employees/export/pdf")]
        public async Task<IActionResult> ExportEmployeesPdf(int departmentId, int page, int pageSize)
        {
            var query = new GetEmployeesPagedQuery(
                departmentId,
                page,
                pageSize,
                null,
                null,
                null
            );

            var result = await _mediator.Send(query);

            var pdf = QuestPDF.Fluent.Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(QuestPDF.Helpers.PageSizes.A4);
                    page.Margin(30);

                    page.Content().Column(column =>
                    {
                        column.Item().Text("Employees Report")
                            .FontSize(18)
                            .Bold()
                            .AlignCenter();

                        column.Item().Height(15);

                        column.Item().Border(1).BorderColor("#9CA3AF").Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(1);
                                columns.RelativeColumn(1);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(1);
                                columns.RelativeColumn(1);
                            });

                            // HEADER
                            table.Header(header =>
                            {
                                header.Cell().Element(HeaderCell).Text("First Name").Bold();
                                header.Cell().Element(HeaderCell).Text("Last Name").Bold();
                                header.Cell().Element(HeaderCell).Text("Email").Bold();
                                header.Cell().Element(HeaderCell).Text("Hire Date").Bold();
                                header.Cell().Element(HeaderCell).Text("Salary").Bold();
                            });

                            // BODY
                            foreach (var e in result.Items)
                            {
                                table.Cell().Element(RowCell).Text(e.FirstName);
                                table.Cell().Element(RowCell).Text(e.LastName);
                                table.Cell().Element(RowCell).Text(e.Email);
                                table.Cell().Element(RowCell).Text(e.HireDate.ToString("dd MMM yyyy"));
                                table.Cell().Element(RowCell).Text($"₹ {e.Salary:N0}");
                            }
                        });
                    });

                });
            }).GeneratePdf();

            return File(pdf, "application/pdf", "Employees.pdf");
        }   




        #endregion

        #endregion

    }
}
