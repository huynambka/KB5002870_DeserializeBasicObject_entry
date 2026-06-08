using System.Web.Http;
using System.Web.Http.Description;
using System.Web.OData.Extensions;
using System.Web.OData.Results;

namespace System.Web.OData;

[ApiExplorerSettings(IgnoreApi = true)]
[ODataFormatting]
[ODataRouting]
public abstract class ODataController : ApiController
{
	protected override void Dispose(bool disposing)
	{
		if (disposing && ((ApiController)this).Request != null)
		{
			((ApiController)this).Request.DeleteRequestContainer(dispose: true);
		}
		((ApiController)this).Dispose(disposing);
	}

	protected virtual CreatedODataResult<TEntity> Created<TEntity>(TEntity entity)
	{
		if (entity == null)
		{
			throw Error.ArgumentNull("entity");
		}
		return new CreatedODataResult<TEntity>(entity, (ApiController)(object)this);
	}

	protected virtual UpdatedODataResult<TEntity> Updated<TEntity>(TEntity entity)
	{
		if (entity == null)
		{
			throw Error.ArgumentNull("entity");
		}
		return new UpdatedODataResult<TEntity>(entity, (ApiController)(object)this);
	}
}
