using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class ConvertObjectTag
{
	private const string MANAGED_METADATA = "Microsoft Entity Picker";

	private const string WorkflowEnabled = "WorkflowEnabled";

	private const string AcceptAnyEmailAddressObjTag = "AcceptAnyEmailAddress";

	internal static void ProcessObjectTag(XslElement element, BaseControl control, Solution solution)
	{
		if (element != null)
		{
			if (element.ChildInstructions.Count > 0)
			{
				control.ObjectTagDictionary = new Dictionary<string, string>();
				control.HasObjectTag = true;
			}
			if (element.Attributes != null && element.Attributes.Count > 0)
			{
				List<XslAttribute>.Enumerator enumerator = element.Attributes.GetEnumerator();
				while (enumerator.MoveNext())
				{
					if (!control.ObjectTagDictionary.ContainsKey(enumerator.Current.Name.Name))
					{
						control.ObjectTagDictionary.Add(enumerator.Current.Name.Name, enumerator.Current.GetValue());
					}
					else
					{
						WriteErrorInformation(control, enumerator.Current.Name.Name, element.Name.Name);
					}
				}
			}
			for (int i = 0; i < element.ChildInstructions.Count; i++)
			{
				if (element.ChildInstructions[i] is XslElement)
				{
					if (!control.ObjectTagDictionary.ContainsKey(element.ChildInstructions[i].GetAttribute("name").GetValue()))
					{
						control.ObjectTagDictionary.Add(element.ChildInstructions[i].GetAttribute("name").GetValue(), element.ChildInstructions[i].GetAttribute("value").GetValue());
					}
					else
					{
						WriteErrorInformation(control, element.ChildInstructions[i].GetAttribute("name").GetValue(), element.Name.Name);
					}
				}
			}
		}
		WriteExtenedParseXPathInformation(control);
		WriteSolutionInformation(control, solution);
	}

	private static void WriteExtenedParseXPathInformation(BaseControl control)
	{
		if (control.ObjectTagDictionary == null)
		{
			return;
		}
		CustomControl customControl = control as CustomControl;
		if (customControl.XPathList == null)
		{
			customControl.XPathList = new List<string>();
		}
		List<string> managedMetaDataXPathConstants = CustomControlsManifest.GetManagedMetaDataXPathConstants("Microsoft Entity Picker");
		foreach (string item in managedMetaDataXPathConstants)
		{
			if (control.ObjectTagDictionary.ContainsKey(item))
			{
				string text = control.ObjectTagDictionary[item];
				if (!string.IsNullOrEmpty(text))
				{
					customControl.XPathList.Add(text);
				}
			}
		}
	}

	private static void WriteErrorInformation(BaseControl control, string elementName, string errorValue)
	{
		string output = string.Format(CultureInfo.InvariantCulture, "Duplicate duplicate value {0} found while converting {1}", new object[2] { errorValue, elementName });
		ULS.SendTraceTag(1831876973u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Unexpected, output);
		control.Solution.ConverterLog.Add(ConverterLogId.ConverterXslParseObjectTag, ConverterLogLocation.Create(), elementName);
	}

	private static void WriteSolutionInformation(BaseControl control, Solution solution)
	{
		if (solution.Information.IsPartialTrustEnabled && PartialTrustExecutorHelper.IsPartialTrustAppDomain)
		{
			WriteSolutionInformationForPTC(control, solution);
		}
		else
		{
			WriteSolutionInformationInternal(control, solution);
		}
	}

	private static void WriteSolutionInformationInternal(BaseControl control, Solution solution)
	{
		if (control.ObjectTagDictionary != null && solution != null)
		{
			control.ObjectTagDictionary.Add("WorkflowEnabled", solution.Information.WorkflowEnabled ? "true" : "false");
			control.ObjectTagDictionary.Add("AcceptAnyEmailAddress", solution.Information.WorkflowEnabled ? "true" : "false");
		}
	}

	private static void WriteSolutionInformationForPTC(BaseControl control, Solution solution)
	{
		if (control.ObjectTagDictionary != null && solution != null)
		{
			control.ObjectTagDictionary.Add("WorkflowEnabled", "false");
			control.ObjectTagDictionary.Add("AcceptAnyEmailAddress", "false");
		}
	}
}
