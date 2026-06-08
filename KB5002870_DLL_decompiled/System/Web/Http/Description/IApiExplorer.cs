using System.Collections.ObjectModel;

namespace System.Web.Http.Description;

public interface IApiExplorer
{
	Collection<ApiDescription> ApiDescriptions { get; }
}
