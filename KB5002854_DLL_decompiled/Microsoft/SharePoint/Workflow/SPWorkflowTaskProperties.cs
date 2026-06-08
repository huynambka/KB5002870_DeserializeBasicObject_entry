using System;
using System.Collections;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Workflow;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableExcludeInterface(SubsetCallableExcludeMemberType.UnsupportedExternalType, ExcludeInterface = typeof(ISerializable))]
[SubsetCallableType]
public class SPWorkflowTaskProperties : SPAutoSerializingObject, ISerializable
{
	private static readonly Guid SharePoint2010WorkflowLoggingKillswitch = new Guid("606E7305-FCBE-4515-8F56-E151398E6D7C");

	[Persisted]
	private Hashtable m_ExtendedProperties = new Hashtable();

	public int TaskType
	{
		get
		{
			if (!ExtendedProperties.ContainsKey(SPBuiltInFieldId.TaskType) || ExtendedProperties[SPBuiltInFieldId.TaskType] == null)
			{
				return 0;
			}
			if (ExtendedProperties[SPBuiltInFieldId.TaskType] is string)
			{
				return int.Parse((string)ExtendedProperties[SPBuiltInFieldId.TaskType], CultureInfo.InvariantCulture);
			}
			return (int)ExtendedProperties[SPBuiltInFieldId.TaskType];
		}
		set
		{
			ExtendedProperties[SPBuiltInFieldId.TaskType] = value;
		}
	}

	public DateTime StartDate
	{
		get
		{
			return GetDateFromProperties(ExtendedProperties, SPBuiltInFieldId.StartDate);
		}
		set
		{
			ExtendedProperties[SPBuiltInFieldId.StartDate] = value;
		}
	}

	public DateTime DueDate
	{
		get
		{
			return GetDateFromProperties(ExtendedProperties, SPBuiltInFieldId.TaskDueDate);
		}
		set
		{
			if (value != DateTime.MinValue)
			{
				ExtendedProperties[SPBuiltInFieldId.TaskDueDate] = value;
			}
		}
	}

	public string AssignedTo
	{
		get
		{
			return (string)ExtendedProperties[SPBuiltInFieldId.AssignedTo];
		}
		set
		{
			ExtendedProperties[SPBuiltInFieldId.AssignedTo] = value;
		}
	}

	public string Description
	{
		get
		{
			return (string)ExtendedProperties[SPBuiltInFieldId.Body];
		}
		set
		{
			ExtendedProperties[SPBuiltInFieldId.Body] = value;
		}
	}

	public string Title
	{
		get
		{
			return (string)ExtendedProperties[SPBuiltInFieldId.Title];
		}
		set
		{
			ExtendedProperties[SPBuiltInFieldId.Title] = value;
		}
	}

	public string OnBehalfEmail
	{
		get
		{
			return (string)ExtendedProperties[SPBuiltInFieldId.OffsiteParticipant];
		}
		set
		{
			if (value != null && value.Length > 255)
			{
				throw new ArgumentException();
			}
			ExtendedProperties[SPBuiltInFieldId.OffsiteParticipant] = value;
		}
	}

	public string OnBehalfReason
	{
		get
		{
			return (string)ExtendedProperties[SPBuiltInFieldId.OffsiteParticipantReason];
		}
		set
		{
			if (value != null && value.Length > 255)
			{
				throw new ArgumentException();
			}
			ExtendedProperties[SPBuiltInFieldId.OffsiteParticipantReason] = value;
		}
	}

	public bool SendEmailNotification
	{
		get
		{
			if (ExtendedProperties[SPBuiltInFieldId.SendEmailNotification] == null)
			{
				return true;
			}
			return (bool)ExtendedProperties[SPBuiltInFieldId.SendEmailNotification];
		}
		set
		{
			ExtendedProperties[SPBuiltInFieldId.SendEmailNotification] = value;
		}
	}

	public string EmailBody
	{
		get
		{
			return (string)ExtendedProperties[SPBuiltInFieldId.EmailBody];
		}
		set
		{
			ExtendedProperties[SPBuiltInFieldId.EmailBody] = value;
		}
	}

	public bool HasCustomEmailBody
	{
		get
		{
			if (ExtendedProperties[SPBuiltInFieldId.HasCustomEmailBody] == null)
			{
				return false;
			}
			return (bool)ExtendedProperties[SPBuiltInFieldId.HasCustomEmailBody];
		}
		set
		{
			ExtendedProperties[SPBuiltInFieldId.HasCustomEmailBody] = value;
		}
	}

	public float PercentComplete
	{
		get
		{
			if (ExtendedProperties[SPBuiltInFieldId.PercentComplete] == null)
			{
				return 0f;
			}
			if (ExtendedProperties[SPBuiltInFieldId.PercentComplete] is string)
			{
				return float.Parse((string)ExtendedProperties[SPBuiltInFieldId.PercentComplete], CultureInfo.InvariantCulture);
			}
			return (float)ExtendedProperties[SPBuiltInFieldId.PercentComplete];
		}
		set
		{
			ExtendedProperties[SPBuiltInFieldId.PercentComplete] = value;
		}
	}

	public int TaskItemId
	{
		get
		{
			if (ExtendedProperties[SPBuiltInFieldId.ID] == null)
			{
				return -1;
			}
			return (int)ExtendedProperties[SPBuiltInFieldId.ID];
		}
		set
		{
			ExtendedProperties[SPBuiltInFieldId.ID] = value;
		}
	}

	public Hashtable ExtendedProperties => m_ExtendedProperties;

	public SPWorkflowTaskProperties()
	{
		Initialize(null, null);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
	protected SPWorkflowTaskProperties(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.SerializationFormatter)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
	}

	private void SetExtendedProperty(SPListItem task, string key, object value)
	{
		SPField sPField = task?.Fields.GetField(key, bThrowException: false);
		if (task != null && sPField != null)
		{
			if (sPField.FieldValueType == typeof(DateTime) && value is string && string.IsNullOrEmpty((string)value))
			{
				value = null;
			}
			else if (sPField.Type == SPFieldType.User)
			{
				if (sPField.FieldValueType == typeof(SPFieldUserValueCollection) && value != null)
				{
					value = value.ToString();
				}
				SPFieldUserValue sPFieldUserValue = new SPFieldUserValue(task.Web, value.ToString());
				if (sPFieldUserValue.User != null)
				{
					value = sPFieldUserValue.User.LoginName;
				}
				else if (sPFieldUserValue.LookupId != 0)
				{
					try
					{
						value = task.Web.SiteGroups.GetByID(sPFieldUserValue.LookupId).Name;
					}
					catch (SPException ex)
					{
						if (!SPKillSwitch.IsActivated(SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
						{
							ULS.SendExceptionTag(23454020u, ULSCat.msoulscat_WSS_Workflow, ex);
						}
					}
				}
			}
			ExtendedProperties[sPField.Id] = value;
		}
		else
		{
			ExtendedProperties[key] = value;
		}
	}

	internal SPWorkflowTaskProperties(SPListItem task, SPItemEventDataCollection eventprops, XmlDocument xdExtraProps)
	{
		m_ExtendedProperties = new Hashtable();
		foreach (object key in eventprops.Properties.Keys)
		{
			if (key is string)
			{
				SetExtendedProperty(task, (string)key, eventprops.Properties[key]);
			}
			else if (key is Guid)
			{
				ExtendedProperties[key] = eventprops.Properties[key];
			}
		}
		if (eventprops["ID"] != null)
		{
			ExtendedProperties[SPBuiltInFieldId.ID] = eventprops["ID"];
		}
		foreach (object key2 in eventprops.ChangedProperties.Keys)
		{
			if (key2 is string)
			{
				SetExtendedProperty(task, (string)key2, eventprops.ChangedProperties[key2]);
			}
			else if (key2 is Guid)
			{
				ExtendedProperties[key2] = eventprops.Properties[key2];
			}
		}
		Initialize(task, xdExtraProps);
	}

	private void Initialize(SPListItem task, XmlDocument xd)
	{
		if (xd == null || xd.FirstChild == null)
		{
			return;
		}
		XmlNode firstChild = xd.FirstChild;
		foreach (XmlAttribute attribute in firstChild.Attributes)
		{
			string key = attribute.LocalName.Substring(4);
			SetExtendedProperty(task, key, attribute.Value);
		}
	}

	private static DateTime GetDateFromProperties(Hashtable props, object key)
	{
		DateTime result = DateTime.MinValue;
		if (props.ContainsKey(key))
		{
			object obj = props[key];
			if (obj is DateTime)
			{
				result = (DateTime)obj;
			}
			else
			{
				string text = (string)obj;
				if (!string.IsNullOrEmpty(text))
				{
					result = DateTime.Parse(text, CultureInfo.InvariantCulture);
				}
			}
		}
		return result;
	}
}
