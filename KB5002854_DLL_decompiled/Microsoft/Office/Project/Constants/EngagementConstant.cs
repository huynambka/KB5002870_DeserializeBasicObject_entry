using Microsoft.Office.Project.DataEdit.Obj;

namespace Microsoft.Office.Project.Constants;

internal static class EngagementConstant
{
	internal static readonly ProjProperty s_prop_engagement_guid = new ProjProperty(1u, 436207617u, 16u, 5u, null);

	internal static readonly ProjProperty s_prop_engagement_name = new ProjProperty(2u, 436207618u, uint.MaxValue, 8u, null);

	internal static readonly ProjProperty s_prop_engagement_project_guid = new ProjProperty(3u, 436207619u, 16u, 5u, null);

	internal static readonly ProjProperty s_prop_engagement_project_name = new ProjProperty(4u, 436207620u, uint.MaxValue, 8u, null);

	internal static readonly ProjProperty s_prop_engagement_resource_guid = new ProjProperty(5u, 436207621u, 16u, 5u, null);

	internal static readonly ProjProperty s_prop_engagement_resource_name = new ProjProperty(6u, 436207622u, uint.MaxValue, 8u, null);

	internal static readonly ProjProperty s_prop_engagement_last_modified_by_resource_guid = new ProjProperty(7u, 436207623u, 16u, 5u, null);

	internal static readonly ProjProperty s_prop_engagement_last_modified_by_resource_name = new ProjProperty(8u, 436207624u, uint.MaxValue, 8u, null);

	internal static readonly ProjProperty s_prop_engagement_submitter_resource_guid = new ProjProperty(9u, 436207625u, 16u, 5u, null);

	internal static readonly ProjProperty s_prop_engagement_submitter_resource_name = new ProjProperty(10u, 436207626u, uint.MaxValue, 8u, null);

	internal static readonly ProjProperty s_prop_engagement_reviewer_resource_guid = new ProjProperty(11u, 436207627u, 16u, 5u, null);

	internal static readonly ProjProperty s_prop_engagement_reviewer_resource_name = new ProjProperty(12u, 436207628u, uint.MaxValue, 8u, null);

	internal static readonly ProjProperty s_prop_engagement_created_date = new ProjProperty(13u, 436207629u, 4u, 6u, null);

	internal static readonly ProjProperty s_prop_engagement_submitted_date = new ProjProperty(14u, 436207630u, 4u, 6u, null);

	internal static readonly ProjProperty s_prop_engagement_reviewed_date = new ProjProperty(15u, 436207631u, 4u, 6u, null);

	internal static readonly ProjProperty s_prop_engagement_last_modified_date = new ProjProperty(16u, 436207632u, 4u, 6u, null);

	internal static readonly ProjProperty s_prop_engagement_draft_start_date = new ProjProperty(17u, 436207633u, 4u, 6u, null);

	internal static readonly ProjProperty s_prop_engagement_draft_finish_date = new ProjProperty(18u, 436207634u, 4u, 6u, null);

	internal static readonly ProjProperty s_prop_engagement_draft_max_units = new ProjProperty(19u, 436207635u, 8u, 11u, null);

	internal static readonly ProjProperty s_prop_engagement_draft_work = new ProjProperty(20u, 436207636u, 8u, 2u, null);

	internal static readonly ProjProperty s_prop_engagement_proposed_start_date = new ProjProperty(21u, 436207637u, 4u, 6u, null);

	internal static readonly ProjProperty s_prop_engagement_proposed_finish_date = new ProjProperty(22u, 436207638u, 4u, 6u, null);

	internal static readonly ProjProperty s_prop_engagement_proposed_max_units = new ProjProperty(23u, 436207639u, 8u, 11u, null);

	internal static readonly ProjProperty s_prop_engagement_proposed_work = new ProjProperty(24u, 436207640u, 8u, 2u, null);

	internal static readonly ProjProperty s_prop_engagement_committed_start_date = new ProjProperty(25u, 436207641u, 4u, 6u, null);

	internal static readonly ProjProperty s_prop_engagement_committed_finish_date = new ProjProperty(26u, 436207642u, 4u, 6u, null);

	internal static readonly ProjProperty s_prop_engagement_committed_max_units = new ProjProperty(27u, 436207643u, 8u, 11u, null);

	internal static readonly ProjProperty s_prop_engagement_committed_work = new ProjProperty(28u, 436207644u, 8u, 2u, null);

	internal static readonly ProjProperty s_prop_engagement_status = new ProjProperty(29u, 436207645u, 2u, 9u, null);

	internal static readonly ProjProperty s_prop_engagement_draft_revision_counter = new ProjProperty(30u, 436207646u, 4u, 7u, null);

	internal static readonly ProjProperty s_prop_engagement_proposed_revision_counter = new ProjProperty(31u, 436207647u, 4u, 7u, null);

	internal static readonly ProjProperty s_prop_engagement_committed_revision_counter = new ProjProperty(32u, 436207648u, 4u, 7u, null);

	internal static readonly ProjProperty s_prop_engagement_draft_work_table = new ProjProperty(33u, 436207649u, uint.MaxValue, 9u, null);

	internal static readonly ProjProperty s_prop_engagement_proposed_work_table = new ProjProperty(34u, 436207650u, uint.MaxValue, 9u, null);

	internal static readonly ProjProperty s_prop_engagement_committed_work_table = new ProjProperty(35u, 436207651u, uint.MaxValue, 9u, null);

	internal static readonly ProjProperty s_prop_engagement_draft_contour_customized = new ProjProperty(36u, 436207652u, 2u, 4u, null);

	internal static readonly ProjProperty s_prop_engagement_proposed_contour_customized = new ProjProperty(37u, 436207653u, 2u, 4u, null);

	internal static readonly ProjProperty s_prop_engagement_committed_contour_customized = new ProjProperty(38u, 436207654u, 2u, 4u, null);

	internal static readonly ProjProperty[] s_rg_engagementproperties = new ProjProperty[39]
	{
		null, s_prop_engagement_guid, s_prop_engagement_name, s_prop_engagement_project_guid, s_prop_engagement_project_name, s_prop_engagement_resource_guid, s_prop_engagement_resource_name, s_prop_engagement_last_modified_by_resource_guid, s_prop_engagement_last_modified_by_resource_name, s_prop_engagement_submitter_resource_guid,
		s_prop_engagement_submitter_resource_name, s_prop_engagement_reviewer_resource_guid, s_prop_engagement_reviewer_resource_name, s_prop_engagement_created_date, s_prop_engagement_submitted_date, s_prop_engagement_reviewed_date, s_prop_engagement_last_modified_date, s_prop_engagement_draft_start_date, s_prop_engagement_draft_finish_date, s_prop_engagement_draft_max_units,
		s_prop_engagement_draft_work, s_prop_engagement_proposed_start_date, s_prop_engagement_proposed_finish_date, s_prop_engagement_proposed_max_units, s_prop_engagement_proposed_work, s_prop_engagement_committed_start_date, s_prop_engagement_committed_finish_date, s_prop_engagement_committed_max_units, s_prop_engagement_committed_work, s_prop_engagement_status,
		s_prop_engagement_draft_revision_counter, s_prop_engagement_proposed_revision_counter, s_prop_engagement_committed_revision_counter, s_prop_engagement_draft_work_table, s_prop_engagement_proposed_work_table, s_prop_engagement_committed_work_table, s_prop_engagement_draft_contour_customized, s_prop_engagement_proposed_contour_customized, s_prop_engagement_committed_contour_customized
	};
}
