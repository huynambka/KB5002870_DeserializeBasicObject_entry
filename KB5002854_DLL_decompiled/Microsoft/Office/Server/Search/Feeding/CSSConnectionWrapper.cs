using System.ServiceModel;
using System.ServiceModel.Channels;
using Microsoft.Ceres.ContentEngine.Services.SubmissionService;

namespace Microsoft.Office.Server.Search.Feeding;

internal class CSSConnectionWrapper : ClientBase<IContentSubmissionService>
{
	public IContentSubmissionService Service => base.Channel;

	public CSSConnectionWrapper(Binding binding, EndpointAddress remoteAddress)
		: base(binding, remoteAddress)
	{
	}
}
