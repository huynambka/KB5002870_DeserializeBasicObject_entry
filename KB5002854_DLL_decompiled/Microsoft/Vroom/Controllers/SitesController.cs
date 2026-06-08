using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.ModelBinding;
using System.Web.OData.Query;
using System.Web.OData.Routing;
using Microsoft.OneDrive.Utilities;
using Microsoft.Vroom.Application.Routing;
using Microsoft.Vroom.Models;
using Microsoft.Vroom.Models.Attributes;
using Microsoft.Vroom.Models.SitesApi;
using Microsoft.Vroom.Wrappers;

namespace Microsoft.Vroom.Controllers;

internal class SitesController : VroomControllerBase
{
	private readonly IModelHydrator<ISPSite, ISPWeb, Site> siteHydrator;

	public SitesController(IModelHydrator<ISPSite, ISPWeb, Site> siteHydrator)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)siteHydrator, "siteHydrator");
		this.siteHydrator = siteHydrator;
	}

	[HttpGet]
	[HttpHead]
	[ODataRoute("sites({siteKey})")]
	[ODataRoute("sites({siteKey})/oneDrive.getByPath(path={pathKey})")]
	public Task<IHttpActionResult> GetSiteAsync([ModelBinder] IResourceHandle resourceHandle, ODataQueryOptions<Site> queryOptions)
	{
		ResourceHandle resourceHandle2 = (ResourceHandle)(object)resourceHandle;
		Site site = new Site();
		siteHydrator.Hydrate(site, resourceHandle2.GetSite(), resourceHandle2.GetWeb(), (ODataQueryOptions)(object)queryOptions);
		return Task.FromResult<IHttpActionResult>((IHttpActionResult)(object)((VroomControllerBase)this).Ok<Site>(site, (IResponsePathBuilder)null, (string)null, (string)null, true));
	}

	[HttpGet]
	[Operation(Name = "getByPath", ReturnType = typeof(Site), ApplyToType = typeof(Site), IsComposable = true)]
	[OperationParameter(Name = "path", ParameterType = typeof(string), IsOptional = false)]
	public void GetByPath()
	{
	}
}
