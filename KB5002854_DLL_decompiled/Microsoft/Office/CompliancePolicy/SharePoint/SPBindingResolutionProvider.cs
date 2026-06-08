using System;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

internal sealed class SPBindingResolutionProvider : BindingResolutionProvider
{
	public override BindingMetadata TryResolve(BindingMetadata bindingMetadata)
	{
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected O, but got Unknown
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected O, but got Unknown
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Expected O, but got Unknown
		if (string.Equals(bindingMetadata.ImmutableIdentity, "All", StringComparison.OrdinalIgnoreCase))
		{
			return bindingMetadata;
		}
		SPWebApplication val = null;
		object syncAgentHost = base.SyncAgentContext.SyncAgentHost;
		SPJobDefinition val2 = (SPJobDefinition)((syncAgentHost is SPJobDefinition) ? syncAgentHost : null);
		if ((SPPersistedObject)(object)val2 != (SPPersistedObject)null)
		{
			SPPersistedObject parent = ((SPPersistedObject)val2).Parent;
			val = (SPWebApplication)(object)((parent is SPWebApplication) ? parent : null);
		}
		if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
		{
			return null;
		}
		BindingMetadata bindingMetadata2 = null;
		try
		{
			SPContainerId sPContainerId = null;
			SPContainerId sPContainerId2 = SPContainerId.Create(bindingMetadata.ImmutableIdentity);
			switch (sPContainerId2.ContainerType)
			{
			case SPContainerType.Site:
			{
				if (!SPSite.Exists(sPContainerId2.SiteUrl))
				{
					break;
				}
				SPSite val5 = new SPSite(sPContainerId2.SiteUrl.ToString());
				try
				{
					if (((SPPersistedObject)val5.WebApplication).Id == ((SPPersistedObject)val).Id)
					{
						sPContainerId = SPContainerId.CreateFromSite(val5);
					}
				}
				finally
				{
					((IDisposable)val5)?.Dispose();
				}
				break;
			}
			case SPContainerType.Web:
			{
				SPSite val3 = new SPSite(sPContainerId2.SiteUrl.ToString());
				try
				{
					if (((SPPersistedObject)val3.WebApplication).Id == ((SPPersistedObject)val).Id)
					{
						SPWeb val4 = new SPWeb(val3, sPContainerId2.SiteUrl.ToString());
						try
						{
							sPContainerId = SPContainerId.CreateFromWeb(val4);
						}
						finally
						{
							((IDisposable)val4)?.Dispose();
						}
					}
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
				break;
			}
			}
			if (sPContainerId != null)
			{
				bindingMetadata2 = new BindingMetadata(sPContainerId.Title, sPContainerId.SiteUrl.ToString(), sPContainerId.Serialize());
				bindingMetadata2.Workload = bindingMetadata.Workload;
			}
		}
		catch (Exception exception)
		{
			base.SyncAgentContext.LogProvider.LogOneEntry("BindingResolutionProvider", string.Empty, string.Empty, ExecutionLog.EventType.Error, "BindingResolutionProvider error", "BindingResolutionProvider error", exception);
		}
		return bindingMetadata2;
	}
}
