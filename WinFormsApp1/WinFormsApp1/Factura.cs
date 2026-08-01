using System;
using System.IO;
using iText.IO.Image;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using iText.Kernel.Geom;
using Produse;
using User;
using iText.Layout.Borders;

namespace Facturi
{
    public class Factura
    {
        private Client client;
        private string logoPath = "logo.png";

        public Factura(Client client)
        {
            this.client = client;
        }

        public void Generare(string fileName)
        {
            
            using (var writer = new PdfWriter(fileName))
            {
                
                using (var pdf = new PdfDocument(writer))
                {
                    
                    using (var document = new Document(pdf, PageSize.A4))
                    {
                        
                        document.SetMargins(20, 20, 20, 20);

                        
                        AddLogo(document);

                       
                        AddHeaderInfo(document);

                        
                        AddInvoiceDetails(document);

                        
                        AddProductTable(document);

                        
                        AddTotals(document);

                        
                        AddFooter(document);
                    }
                }
            }

           
            Console.WriteLine("Factura salvata cu succes in format PDF!");
        }

        private void AddLogo(Document document)
        {
            try
            {
                iText.Layout.Element.Image logo = new iText.Layout.Element.Image(ImageDataFactory.Create(logoPath)).ScaleToFit(100, 100).SetMarginBottom(20);
                document.Add(logo);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading logo image: {ex.Message}");
            }
        }

        private void AddHeaderInfo(Document document)
        {
            
            Table headerTable = new Table(UnitValue.CreatePercentArray(new float[] { 1, 1 })).UseAllAvailableWidth();
            headerTable.SetFontSize(10);

            
            Cell furnizorCell = new Cell();
            furnizorCell.Add(new Paragraph("Furnizor").SetBold().SetFontSize(12));
            furnizorCell.Add(new Paragraph("Nume Furnizor").SetFontSize(10).SetBorderBottom(new SolidBorder(1)));
            furnizorCell.Add(new Paragraph("Nr. Reg. Com: ").SetFontSize(10).SetBorderBottom(new SolidBorder(1)));
            furnizorCell.Add(new Paragraph("CIF: ").SetFontSize(10).SetBorderBottom(new SolidBorder(1)));
            furnizorCell.Add(new Paragraph("Adresa: ").SetFontSize(10).SetBorderBottom(new SolidBorder(1)));
            furnizorCell.Add(new Paragraph("Email: ").SetFontSize(10).SetBorderBottom(new SolidBorder(1)));
            furnizorCell.Add(new Paragraph("Tel: ").SetFontSize(10).SetBorderBottom(new SolidBorder(1)));
            furnizorCell.Add(new Paragraph("Banca: ").SetFontSize(10).SetBorderBottom(new SolidBorder(1)));
            furnizorCell.Add(new Paragraph("Cont: ").SetFontSize(10).SetBorderBottom(new SolidBorder(1)));

            
            Cell clientCell = new Cell();
            clientCell.Add(new Paragraph("Client").SetBold().SetFontSize(12));
            clientCell.Add(new Paragraph("" + client.Name).SetFontSize(10).SetBorderBottom(new SolidBorder(1)));
            clientCell.Add(new Paragraph("Nr. Reg. Com: ").SetFontSize(10).SetBorderBottom(new SolidBorder(1)));
            clientCell.Add(new Paragraph("CIF: ").SetFontSize(10).SetBorderBottom(new SolidBorder(1)));
            clientCell.Add(new Paragraph("Adresa: ").SetFontSize(10).SetBorderBottom(new SolidBorder(1)));
            clientCell.Add(new Paragraph("Email: ").SetFontSize(10).SetBorderBottom(new SolidBorder(1)));
            clientCell.Add(new Paragraph("Banca: ").SetFontSize(10).SetBorderBottom(new SolidBorder(1)));
            clientCell.Add(new Paragraph("Cont: ").SetFontSize(10).SetBorderBottom(new SolidBorder(1)));

            
            headerTable.AddCell(furnizorCell);
            headerTable.AddCell(clientCell);

            
            document.Add(headerTable);
        }

        private void AddInvoiceDetails(Document document)
        {
            
            document.Add(new Paragraph($"Factura seria: F  nr.: 1 data: {DateTime.Now.ToString("dd.MM.yyyy")} Cota TVA: 19%")
                .SetBold().SetFontSize(12).SetMarginTop(20));
        }

        private void AddProductTable(Document document)
        {
            
            Table table = new Table(UnitValue.CreatePercentArray(new float[] { 3, 1, 1, 1, 1, 1 })).UseAllAvailableWidth();
            table.SetFontSize(10);
            table.AddHeaderCell(new Cell().Add(new Paragraph("Denumire produse sau servicii")).SetBold().SetTextAlignment(TextAlignment.CENTER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("U.M.")).SetBold().SetTextAlignment(TextAlignment.CENTER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Cant.")).SetBold().SetTextAlignment(TextAlignment.CENTER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Pret unitar")).SetBold().SetTextAlignment(TextAlignment.CENTER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("TVA")).SetBold().SetTextAlignment(TextAlignment.CENTER));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Total")).SetBold().SetTextAlignment(TextAlignment.CENTER));

            
            foreach (Produs_alimentar produs in client.Pa)
            {
                table.AddCell(new Cell().Add(new Paragraph(produs.Denumire)).SetTextAlignment(TextAlignment.LEFT));
                table.AddCell(new Cell().Add(new Paragraph("buc")).SetTextAlignment(TextAlignment.CENTER)); 
                table.AddCell(new Cell().Add(new Paragraph(produs.Stoc.ToString())).SetTextAlignment(TextAlignment.RIGHT));
                table.AddCell(new Cell().Add(new Paragraph(produs.Pret.ToString("F2"))).SetTextAlignment(TextAlignment.RIGHT));
                table.AddCell(new Cell().Add(new Paragraph("19.00")).SetTextAlignment(TextAlignment.RIGHT)); 
                table.AddCell(new Cell().Add(new Paragraph((produs.Pret * produs.Stoc).ToString("F2"))).SetTextAlignment(TextAlignment.RIGHT));
            }

            foreach (Produs_nealimentar produs in client.Pna)
            {
                table.AddCell(new Cell().Add(new Paragraph(produs.Denumire)).SetTextAlignment(TextAlignment.LEFT));
                table.AddCell(new Cell().Add(new Paragraph("buc")).SetTextAlignment(TextAlignment.CENTER)); 
                table.AddCell(new Cell().Add(new Paragraph(produs.Stoc.ToString())).SetTextAlignment(TextAlignment.RIGHT));
                table.AddCell(new Cell().Add(new Paragraph(produs.Pret.ToString("F2"))).SetTextAlignment(TextAlignment.RIGHT));
                table.AddCell(new Cell().Add(new Paragraph("19.00")).SetTextAlignment(TextAlignment.RIGHT)); 
                table.AddCell(new Cell().Add(new Paragraph((produs.Pret * produs.Stoc).ToString("F2"))).SetTextAlignment(TextAlignment.RIGHT));
            }

            document.Add(table);
        }

        private void AddTotals(Document document)
        {
            
            double totalWithoutTVA = 0; 
            double totalTVA = 0; 

            foreach (Produs_alimentar produs in client.Pa)
            {
                totalWithoutTVA += produs.Pret * produs.Stoc;
               
                totalTVA += (produs.Pret * produs.Stoc) * 0.19; 
            }

            foreach (Produs_nealimentar produs in client.Pna)
            {
                totalWithoutTVA += produs.Pret * produs.Stoc;
                totalTVA += (produs.Pret * produs.Stoc) * 0.19; 
            }

            
            document.Add(new Paragraph($"Pret fara TVA: {totalWithoutTVA.ToString("F2")}")
                .SetFontSize(10).SetMarginTop(20).SetTextAlignment(TextAlignment.RIGHT));
            document.Add(new Paragraph($"Valoare TVA: {totalTVA.ToString("F2")}")
                .SetFontSize(10).SetTextAlignment(TextAlignment.RIGHT));
            document.Add(new Paragraph($"Total de plata: {(totalWithoutTVA + totalTVA).ToString("F2")}")
                .SetFontSize(12).SetBold().SetTextAlignment(TextAlignment.RIGHT).SetMarginBottom(20));
        }

        private void AddFooter(Document document)
        {
            
            document.Add(new Paragraph("TVA la incasare.")
                .SetFontSize(10).SetItalic().SetMarginTop(20).SetTextAlignment(TextAlignment.CENTER));
        }
    }
}
