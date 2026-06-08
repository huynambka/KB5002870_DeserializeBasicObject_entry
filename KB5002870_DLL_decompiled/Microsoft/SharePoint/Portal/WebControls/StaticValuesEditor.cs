using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.Office.Server.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

internal sealed class StaticValuesEditor : FilterPropertyEditorControl<SPSlicerChoicesWebPart>
{
	private sealed class InternalEditor : TextPropertyEditor<SPSlicerChoicesWebPart>
	{
		private List<FilterValuePair> convertedValues;

		private List<FilterValuePair> FilterValues
		{
			get
			{
				if (convertedValues == null)
				{
					convertedValues = new List<FilterValuePair>();
					Regex regex = new Regex("\\r?\\n", RegexOptions.Singleline);
					string[] array = regex.Split(Value);
					foreach (string text in array)
					{
						string text2 = text.Trim();
						if (text2.Length != 0)
						{
							string text3 = ";";
							Regex regex2 = new Regex("\\s*" + text3 + "\\s*", RegexOptions.Singleline);
							string[] array2 = regex2.Split(text2, 0);
							convertedValues.Add(new FilterValuePair(array2[0], (array2.Length == 1) ? null : array2[1]));
						}
					}
				}
				return convertedValues;
			}
		}

		public InternalEditor()
			: base("AL_values", PropertyValidationType.CustomRequired)
		{
			base.Trimmed = false;
		}

		protected override TextBox CreateEditControl()
		{
			TextBox textBox = base.CreateEditControl();
			textBox.TextMode = TextBoxMode.MultiLine;
			textBox.Wrap = false;
			textBox.Rows = 4;
			return textBox;
		}

		protected override void ApplyChanges(SPSlicerChoicesWebPart webPart)
		{
			webPart.StaticValues = new FilterValuePairCollection(FilterValues);
		}

		protected override void SyncChanges(SPSlicerChoicesWebPart webPart)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (FilterValuePair staticValue in webPart.StaticValues)
			{
				if (stringBuilder.Length != 0)
				{
					stringBuilder.Append("\r\n");
				}
				stringBuilder.Append(staticValue.Value);
				if (staticValue.HasDescription)
				{
					stringBuilder.Append("; ").Append(staticValue.Description);
				}
			}
			Value = stringBuilder.ToString();
		}

		protected override string Validate()
		{
			bool flag = FilterValues.Count > 0 && FilterValues.Count <= 1000;
			if (flag)
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				foreach (FilterValuePair filterValue in FilterValues)
				{
					if (filterValue.Value.Length > 255 || filterValue.Description.Length > 255)
					{
						flag = false;
						break;
					}
					if (dictionary.ContainsKey(filterValue.Value))
					{
						flag = false;
						break;
					}
					dictionary.Add(filterValue.Value, filterValue.Value);
				}
			}
			if (!flag)
			{
				return WCUtil.Text(htmlEncode: false, LocStringId.StaticListFilterFilterWebPart_InvalidChoices);
			}
			return null;
		}
	}

	public StaticValuesEditor()
		: base(StringResourceManager.GetVersionedString15(LocStringId.SlicerChoicesToolpart_ChoiceOptionLabel_Text), (ComposedPropertyEditor<SPSlicerChoicesWebPart>)new InternalEditor())
	{
	}
}
