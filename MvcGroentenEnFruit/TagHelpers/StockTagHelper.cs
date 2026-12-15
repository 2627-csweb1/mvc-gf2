using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Razor.Runtime.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.EntityFrameworkCore;
using MvcGroentenEnFruit.Data;
using MvcGroentenEnFruit.ViewModels;
using System.Reflection;
using static System.Net.Mime.MediaTypeNames;

namespace MvcGroentenEnFruit.TagHelpers
{
    // You may need to install the Microsoft.AspNetCore.Razor.Runtime package into your project
    [HtmlTargetElement("stock")]
    public class StockTagHelper : TagHelper
    {
        GFDbContext _context;
        public StockTagHelper(GFDbContext context)
        {
            _context = context;
        }
       // public List<StockViewModel> MyProperty { get; set; }
        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.Content.AppendHtml(StockDiv());
        }

        private TagBuilder StockDiv()
        {
            TagBuilder tb = new TagBuilder("div");
            tb.Attributes["class"] = "container";
            string[] header = { "Artikel", "Aankopen", "Verkopen", "Stock" };
            tb.InnerHtml.AppendHtml(StockRowHeader(header));
            var stockData = StockQuery();
            if (stockData != null)
            {
                foreach (var stockRow in stockData)
                {
                    tb.InnerHtml.AppendHtml(StockRowData(stockRow));
                }
            }

            return tb;
        }        
        private TagBuilder StockRowHeader(IEnumerable<string> header)
        {
            TagBuilder tb = new TagBuilder("div");
            tb.Attributes["class"] = "row";
            foreach (string col in header)
            {
                tb.InnerHtml.AppendHtml(StockColData("bg-info", col));
            }
            return tb;
        }
        private TagBuilder StockColData(string color, string colData)
        {
            TagBuilder tb = new TagBuilder("div");
            tb.Attributes["class"] = $"col-2 m-2 {color} border border-2 border-dark text-center";
            tb.InnerHtml.Append(colData);
            return tb;
        }
        private TagBuilder StockRowData(StockViewModel data)
        {
            TagBuilder tb = new TagBuilder("div");
            tb.Attributes["class"] = "row";

            tb.InnerHtml.AppendHtml(
            StockColData("bg-primary", data.Artikel));
            tb.InnerHtml.AppendHtml(
            StockColData("bg-primary", data.Aankopen.ToString()));
            tb.InnerHtml.AppendHtml(
            StockColData("bg-primary", data.Verkopen.ToString()));
            tb.InnerHtml.AppendHtml(
            StockColData("bg-primary", data.Stock.ToString()));

            return tb;
        }


        private IQueryable<StockViewModel>? StockQuery()
        {
            var stock = _context.Artikels
                .Include(z => z.VerkoopOrders)
                .Include(z => z.AankoopOrders)
                .Select(x => new StockViewModel
                {
                    ArtikelId = x.ArtikelId,
                    Artikel = x.ArtikelNaam,
                    Aankopen = (x.AankoopOrders == null) ? 0 :
                        x.AankoopOrders.Sum(a => a.Hoeveelheid),
                    Verkopen = (x.VerkoopOrders == null) ? 0 :
                        x.VerkoopOrders.Sum(v => v.Hoeveelheid)
                });
            return stock;
        }
        private IQueryable<StockViewModel>? StockQuery2()
        {
            var stock = _context.Artikels                
                .Select(x => new StockViewModel
                {
                    ArtikelId = x.ArtikelId,
                    Artikel = x.ArtikelNaam,
                    Aankopen = (_context.AankoopOrders.Where(y=>y.ArtikelId == x.ArtikelId) == null) ?
                        0 : 
                        _context.AankoopOrders.Where(y => y.ArtikelId == x.ArtikelId).Select(z=>z.Hoeveelheid).Sum(),
                    Verkopen = (x.VerkoopOrders == null) ? 0 :
                 x.VerkoopOrders.Sum(v => v.Hoeveelheid)
                });
            return stock;
        }
        private IEnumerable<StockViewModel>? StockQuery3()
        {
            var artikels = _context.Artikels;
            List<StockViewModel> stock = new List<StockViewModel>();
            foreach(var artikel in artikels)
            {
                var ak = _context.AankoopOrders.Where(y => y.ArtikelId == artikel.ArtikelId).ToList();
                var vm = new StockViewModel();
                vm.ArtikelId = artikel.ArtikelId;
                vm.Artikel = artikel.ArtikelNaam;
                vm.Aankopen = ak.Sum(x => x.Hoeveelheid);

                stock.Add(vm);
            }

            return stock;
                
        }

    }
}
