using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Test_MVC.CustomTagHelper
{
    [HtmlTargetElement("highlight")]
    public class HighlightTagHelper : TagHelper
    {
        public string Color { get; set; } = "yellow";

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            
            output.Attributes.SetAttribute("style", $"background-color:{Color};");
        }
    }
}
