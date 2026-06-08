using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Microsoft.Office.Server.Search.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ModelXml : WebControl
{
	internal string _xml;

	protected override void CreateChildControls()
	{
		if (_xml != null)
		{
			Controls.Add(new LiteralControl(_xml.Replace("\n", "<br>\n").Replace("      &lt;", "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&lt;").Replace("     &lt;", "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&lt;")
				.Replace("    &lt;", "&nbsp;&nbsp;&nbsp;&nbsp;&lt;")
				.Replace("   &lt;", "&nbsp;&nbsp;&nbsp;&lt;")
				.Replace("  &lt;", "&nbsp;&nbsp;&lt;")
				.Replace(" &lt;", "&nbsp;&lt;")
				.Replace("raw_value=", "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;raw_value=")
				.Replace("pid_mapping=", "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;pid_mapping=")
				.Replace("pids_not_mapped=", "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;pids_not_mapped=")
				.Replace("ext_doc_id=", "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;ext_doc_id=")
				.Replace("tf=", "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;tf=")
				.Replace(" avdl=", "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;avdl=")
				.Replace("rank_score=", "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;rank_score=")
				.Replace("term_weight=", "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;term_weight=")
				.Replace(" dl=", "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; dl=")
				.Replace("context_b=", "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;context_b=")
				.Replace("context_w=", "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;context_w=")));
		}
		else
		{
			Controls.Add(new LiteralControl("Rank log is not available."));
		}
	}
}
