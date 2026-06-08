using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Workflow;
using Microsoft.SharePoint.WorkflowUtil;

namespace Microsoft.SharePoint.WorkflowActions;

[ActivityToolboxDisplay("VSTTSharePointWorkflow", true)]
public class ApplyActivation : Activity
{
	public static DependencyProperty __WorkflowPropertiesProperty = DependencyProperty.Register("__WorkflowProperties", typeof(SPWorkflowActivationProperties), typeof(ApplyActivation));

	public static DependencyProperty __ContextProperty = DependencyProperty.Register("__Context", typeof(WorkflowContext), typeof(ApplyActivation));

	[SRDescription("ApplyActivationWorkflowPropertiesDesc")]
	[ValidationOption(ValidationOption.Required)]
	public SPWorkflowActivationProperties __WorkflowProperties
	{
		get
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			return (SPWorkflowActivationProperties)GetValue(__WorkflowPropertiesProperty);
		}
		set
		{
			SetValue(__WorkflowPropertiesProperty, value);
		}
	}

	[SRDescription("ApplyActivationContextDesc")]
	[ValidationOption(ValidationOption.Required)]
	public WorkflowContext __Context
	{
		get
		{
			return (WorkflowContext)GetValue(__ContextProperty);
		}
		set
		{
			SetValue(__ContextProperty, value);
		}
	}

	protected override ActivityExecutionStatus Execute(ActivityExecutionContext provider)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Expected O, but got Unknown
		if (__Context == null)
		{
			__Context = new WorkflowContext();
		}
		Activity activity = provider.Activity;
		__Context.Initialize(__WorkflowProperties, (IWorkflowWebProvider)provider.GetService(typeof(IWorkflowWebProvider)));
		while (activity.Parent != null)
		{
			activity = activity.Parent;
		}
		Type type = activity.GetType();
		FieldInfo[] fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		Hashtable hashtable;
		if (!string.IsNullOrEmpty(__WorkflowProperties.InitiationData))
		{
			hashtable = XmlUtil.InitXmlToHashtable(__WorkflowProperties.InitiationData);
			string text = __WorkflowProperties.Workflow.ParentAssociation.MetaData["ExtraAssociationData"] as string;
			if (!string.IsNullOrEmpty(text) && __WorkflowProperties.List != null)
			{
				Hashtable hashtable2 = XmlUtil.InitXmlToHashtable(text);
				foreach (DictionaryEntry item in hashtable2)
				{
					SPField fieldById = __WorkflowProperties.List.Fields.GetFieldById(new Guid(item.Value.ToString()), false);
					if (fieldById != null)
					{
						hashtable[item.Key.ToString()] = fieldById.InternalName;
					}
				}
			}
		}
		else
		{
			hashtable = new Hashtable();
		}
		string text2 = null;
		if (__WorkflowProperties.Workflow != null && __WorkflowProperties.Workflow.ParentAssociation != null)
		{
			text2 = __WorkflowProperties.Workflow.ParentAssociation["AssignmentStagesName"] as string;
		}
		Dictionary<string, string> assocOnlyFields = GetAssocOnlyFields();
		FieldInfo[] array = fields;
		foreach (FieldInfo fieldInfo in array)
		{
			if (fieldInfo.FieldType == typeof(DateTime))
			{
				fieldInfo.SetValue(activity, Helper.MinimumSharePointDate());
			}
			if (fieldInfo.Name == "__item")
			{
				if (fieldInfo.FieldType == typeof(int))
				{
					fieldInfo.SetValue(activity, __WorkflowProperties.ItemId);
				}
				else
				{
					fieldInfo.SetValue(activity, (object)new SPItemKey(__WorkflowProperties.ItemId));
				}
			}
			else if (fieldInfo.Name == "__itemId")
			{
				fieldInfo.SetValue(activity, __WorkflowProperties.ItemId);
			}
			else if (fieldInfo.Name == "__list")
			{
				fieldInfo.SetValue(activity, __WorkflowProperties.ListId.ToString());
			}
			else if (fieldInfo.Name == "__web")
			{
				fieldInfo.SetValue(activity, __WorkflowProperties.WebId);
			}
			else if (fieldInfo.Name == "__site")
			{
				fieldInfo.SetValue(activity, __WorkflowProperties.SiteId);
			}
			else if (fieldInfo.Name == "__historylist")
			{
				fieldInfo.SetValue(activity, __WorkflowProperties.HistoryListId.ToString());
			}
			else if (fieldInfo.Name == "__tasklist")
			{
				fieldInfo.SetValue(activity, __WorkflowProperties.TaskListId.ToString());
			}
			else
			{
				if (!hashtable.Contains(fieldInfo.Name))
				{
					continue;
				}
				try
				{
					object obj = null;
					obj = ((!assocOnlyFields.ContainsKey(fieldInfo.Name)) ? ((string)hashtable[fieldInfo.Name]) : assocOnlyFields[fieldInfo.Name]);
					if (obj != null)
					{
						bool flag = false;
						if (obj is string && fieldInfo.Name == text2)
						{
							obj = "<d:Assignments xmlns:d=\"http://schemas.microsoft.com/office/infopath/2009/WSSList/dataFields\">" + (string)obj + "</d:Assignments>";
							flag = true;
						}
						else if (fieldInfo.FieldType.IsAssignableFrom(typeof(DateTime)))
						{
							if (string.Compare(obj.ToString(), "[today]", ignoreCase: true) == 0)
							{
								obj = DateTime.UtcNow;
								obj = Helper.ConvertDateTimeToLocal(__Context, (DateTime)obj);
							}
							else
							{
								DateTime result = DateTime.MinValue;
								if (DateTime.TryParse(obj.ToString(), out result))
								{
									result = Helper.ConvertDateTimeToUtc(null, result);
									result = ((!assocOnlyFields.ContainsKey(fieldInfo.Name)) ? Helper.ConvertDateTimeToLocal(__Context, result, useUserRegionalSettings: true) : Helper.ConvertDateTimeToLocal(__Context, result));
								}
								obj = DateTime.SpecifyKind(result, DateTimeKind.Local);
							}
							flag = true;
						}
						if (!flag && !fieldInfo.FieldType.IsAssignableFrom(obj.GetType()))
						{
							if (fieldInfo.FieldType == typeof(double))
							{
								double result2 = 0.0;
								string s = obj.ToString();
								obj = ((!double.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out result2)) ? ((object)0) : ((object)result2));
							}
							else
							{
								obj = TypeDescriptor.GetConverter(fieldInfo.FieldType).ConvertFrom(null, CultureInfo.InvariantCulture, obj);
							}
						}
					}
					fieldInfo.SetValue(activity, obj);
				}
				catch (Exception)
				{
				}
			}
		}
		return ActivityExecutionStatus.Closed;
	}

	internal Dictionary<string, string> GetAssocOnlyFields()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		if (__WorkflowProperties == null || __WorkflowProperties.Workflow == null || __WorkflowProperties.Workflow.ParentAssociation == null || string.IsNullOrEmpty(__WorkflowProperties.Workflow.ParentAssociation.AssociationData))
		{
			return dictionary;
		}
		string text = __WorkflowProperties.Workflow.ParentAssociation["Instantiation_FieldML"] as string;
		if (string.IsNullOrEmpty(text))
		{
			return dictionary;
		}
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			using XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text));
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		catch (XmlException ex)
		{
			ULS.SendExceptionTag(1715037538u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Workflow, (Exception)ex, "Invalid Xml in Instantiation_FieldML.", new object[0]);
			return dictionary;
		}
		Hashtable hashtable = XmlUtil.InitXmlToHashtable(__WorkflowProperties.Workflow.ParentAssociation.AssociationData);
		XmlNodeList xmlNodeList = xmlDocument.SelectNodes("/Fields/Field[@FormType = 'Association']");
		foreach (XmlNode item in xmlNodeList)
		{
			if (item is XmlElement xmlElement)
			{
				string attribute = xmlElement.GetAttribute("Name");
				if (!string.IsNullOrEmpty(attribute))
				{
					dictionary[attribute] = hashtable[attribute] as string;
				}
			}
		}
		return dictionary;
	}
}
