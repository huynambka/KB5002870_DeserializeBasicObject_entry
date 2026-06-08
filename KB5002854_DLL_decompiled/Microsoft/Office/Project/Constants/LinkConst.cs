using Microsoft.Office.Project.DataEdit.Obj;

namespace Microsoft.Office.Project.Constants;

internal static class LinkConst
{
	internal static readonly ProjProperty s_prop_link_guid = new ProjProperty(1u, 234881025u, 16u, 5u, null);

	internal static readonly ProjProperty s_prop_link_predecessor_task_guid = new ProjProperty(2u, 234881026u, 16u, 5u, null);

	internal static readonly ProjProperty s_prop_link_successor_task_guid = new ProjProperty(3u, 234881027u, 16u, 5u, null);

	internal static readonly ProjProperty s_prop_link_type = new ProjProperty(4u, 234881028u, 2u, 10u, null);

	internal static readonly ProjProperty s_prop_link_lag = new ProjProperty(5u, 234881029u, 4u, 7u, null);

	internal static readonly ProjProperty s_prop_link_lag_format = new ProjProperty(6u, 234881030u, 2u, 10u, null);

	internal static readonly ProjProperty[] s_rg_linkprops = new ProjProperty[7] { null, s_prop_link_guid, s_prop_link_predecessor_task_guid, s_prop_link_successor_task_guid, s_prop_link_type, s_prop_link_lag, s_prop_link_lag_format };
}
