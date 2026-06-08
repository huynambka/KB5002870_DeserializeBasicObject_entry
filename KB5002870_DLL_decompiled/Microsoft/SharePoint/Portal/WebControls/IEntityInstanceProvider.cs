using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface IEntityInstanceProvider
{
	IEntity SelectedConsumerEntity { get; }

	IEntityInstance GetEntityInstance(IView desiredView);

	string GetEntityInstanceId();

	void SetConsumerSystemInstance(ILobSystemInstance systemInstance);

	void SetConsumerEntities(IList<IEntity> entities);
}
