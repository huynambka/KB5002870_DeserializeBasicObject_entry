using System;
using System.Web;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.Office.Server.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

internal sealed class QueryStringParameterNameEditor : FilterPropertyEditorControl<QueryStringFilterWebPart>
{
	private sealed class InternalEditor : TextPropertyEditor<QueryStringFilterWebPart>
	{
		public InternalEditor()
			: base("QueryStringParameterName", "QS_paramName", PropertyValidationType.CustomRequired)
		{
		}

		protected override string Validate()
		{
			string value = Value;
			if (string.Compare(value, HttpUtility.UrlEncode(value), StringComparison.Ordinal) != 0)
			{
				return WCUtil.Text(htmlEncode: false, LocStringId.QueryStringFilter_EnterValidParamName);
			}
			return null;
		}
	}

	public QueryStringParameterNameEditor()
		: base(LocStringId.QueryStringFilter_EnterParameterName, (ComposedPropertyEditor<QueryStringFilterWebPart>)new InternalEditor())
	{
	}
}
