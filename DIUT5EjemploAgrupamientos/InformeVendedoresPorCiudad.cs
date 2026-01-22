using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.Text;
using QuestPDF.Fluent;
using QuestPDF.Helpers;

namespace DIUT5EjemploAgrupamientos
{
    public class InformeVendedoresPorCiudad : IDocument
    {
        private readonly List<Vendedor> _vendedores;

        public InformeVendedoresPorCiudad(List<Vendedor> vendedores)
        {
            _vendedores = vendedores;
        }

        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2, Unit.Centimetre);
                page.DefaultTextStyle(x => x.FontSize(12));

                page.Header().Text("Vendedores por Delegación").SemiBold().FontSize(18);

                page.Content().Column(column =>
                {
                    // Agrupar por ciudad (GroupBy)
                    var grupos = _vendedores.GroupBy(v => v.City).OrderBy(g => g.Key);

                    foreach (var grupo in grupos)
                    {
                        // Group Header
                        column.Item().PaddingTop(20).PaddingBottom(10)
                            .Text($"Delegación: {grupo.Key}")
                            .Bold().FontSize(16).FontColor(Colors.Blue.Darken2);

                        // Details del grupo: Tabla de vendedores
                        column.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn();  // DNI
                                columns.RelativeColumn();  // Nombre
                                columns.RelativeColumn();  // Apellidos
                            });

                            table.Header(header =>
                            {
                                header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("DNI").Bold();
                                header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Nombre").Bold();
                                header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Apellidos").Bold();
                            });

                            foreach (var vendedor in grupo)
                            {
                                table.Cell().Padding(5).Text(vendedor.DNI);
                                table.Cell().Padding(5).Text(vendedor.FirstName);
                                table.Cell().Padding(5).Text(vendedor.LastName);
                            }
                        });

                        // Subtotal por grupo (recuento)
                        column.Item().PaddingTop(5).PaddingBottom(10)
                            .Text($"Total vendedores en {grupo.Key}: {grupo.Count()}")
                            .SemiBold().AlignRight().FontColor(Colors.Green.Darken1);
                    }

                    // Report Footer: Total general
                    column.Item().PaddingTop(20).PaddingBottom(10)
                        .BorderTop(2).PaddingTop(10)
                        .Text($"Total general de vendedores: {_vendedores.Count}")
                        .Bold().FontSize(14).AlignRight();
                });

                page.Footer().AlignCenter().Text(x =>
                {
                    x.Span("Página ");
                    x.CurrentPageNumber();
                    x.Span(" de ");
                    x.TotalPages();
                });
            });
        }
    }
}
