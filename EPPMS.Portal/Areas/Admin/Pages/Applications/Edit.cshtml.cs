using EPPMS.Application.DTOs.Application.Requests;
using EPPMS.Application.DTOs.Lookup;
using EPPMS.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EPPMS.Portal.Areas.Admin.Pages.Applications
{
    public class EditModel : PageModel
    {
        private readonly IApplicationService _applicationService;
        private readonly ILookupService _lookupService;
        private readonly ICurrentUserService _currentUserService;

        public EditModel(IApplicationService applicationService,ILookupService lookupService, ICurrentUserService currentUserService)
        {
            _applicationService = applicationService;
            _lookupService = lookupService;
            _currentUserService = currentUserService;
        }

        [BindProperty]
        public ApplicationUpdateDTO Application { get; set; } = new();

        public IReadOnlyList<LookupResponseDTO> CurrentHealths { get; private set; } = [];

        public async Task<IActionResult> OnGetAsync(int id)
        {
            CancellationToken cancellationToken = new();
            await LoadLookupsAsync(cancellationToken);
            var application = await _applicationService.GetApplicationDetailsAsync(id);
            if (application == null)
            {
                return NotFound();
            }
            Application.AppId = application.AppId;
            Application.ApplicationModule = application.ApplicationModule;
            Application.Description = application.Description;
            Application.TechDetails = application.TechDetails;
            Application.ProductionUrl = application.ProductionUrl;
            Application.CurrentHealthId = application.CurrentHealthId;
            Application.Notes = application.Notes;

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            CancellationToken cancellationToken = new();
            if (!ModelState.IsValid)
            {
                await LoadLookupsAsync(cancellationToken);
                return Page();
            }

            try
            {
                Application.UpdatedBy = _currentUserService.MSID;
                var result = await _applicationService.UpdateApplicationAsync(Application);
                TempData["Success"] = "Application updated successfully.";
                return RedirectToPage("./Index");
            }
            
            catch(Exception ex)
            {
                return Page();
            }
        }

        private async Task LoadLookupsAsync(CancellationToken cancellationToken)
        {
            CurrentHealths = await _lookupService.GetCurrentHealthsAsync(cancellationToken);
        }
    }
}
