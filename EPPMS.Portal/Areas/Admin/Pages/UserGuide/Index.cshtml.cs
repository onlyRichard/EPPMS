using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EPPMS.Portal.Areas.Admin.Pages.UserGuide;

[Authorize]
public sealed class IndexModel : PageModel
{
    #region Properties
    public string GuideUrl { get; private set; } = string.Empty;
    #endregion

    #region Queries
    public void OnGet()
    {
        ViewData["Title"] = "User Guide";
        GuideUrl = Url.Content("~/documents/EPPMS_Illustrated_Quick_Guide.pdf");
    }
    #endregion
}
