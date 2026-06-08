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

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024C9 RID: 9417
	[SubsetCallableExcludeInterface(SubsetCallableExcludeMemberType.UnsupportedExternalType, ExcludeInterface = typeof(ISerializable))]
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public class SPWorkflowTaskProperties : SPAutoSerializingObject, ISerializable
	{
		// Token: 0x0601706C RID: 94316 RVA: 0x008C8B07 File Offset: 0x008C6D07
		public SPWorkflowTaskProperties()
		{
			this.Initialize(null, null);
		}

		// Token: 0x0601706D RID: 94317 RVA: 0x008C8B22 File Offset: 0x008C6D22
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		protected SPWorkflowTaskProperties(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x0601706E RID: 94318 RVA: 0x008C8B37 File Offset: 0x008C6D37
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.SerializationFormatter)]
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.GetObjectData(info, context);
		}

		// Token: 0x0601706F RID: 94319 RVA: 0x008C8B44 File Offset: 0x008C6D44
		private void SetExtendedProperty(SPListItem task, string key, object value)
		{
			SPField spfield = ((task != null) ? task.Fields.GetField(key, false) : null);
			if (task != null && spfield != null)
			{
				if (spfield.FieldValueType == typeof(DateTime) && value is string && string.IsNullOrEmpty((string)value))
				{
					value = null;
				}
				else if (spfield.Type == SPFieldType.User)
				{
					if (spfield.FieldValueType == typeof(SPFieldUserValueCollection) && value != null)
					{
						value = value.ToString();
					}
					SPFieldUserValue spfieldUserValue = new SPFieldUserValue(task.Web, value.ToString());
					if (spfieldUserValue.User != null)
					{
						value = spfieldUserValue.User.LoginName;
					}
					else if (spfieldUserValue.LookupId != 0)
					{
						try
						{
							value = task.Web.SiteGroups.GetByID(spfieldUserValue.LookupId).Name;
						}
						catch (SPException ex)
						{
							if (!SPKillSwitch.IsActivated(SPWorkflowTaskProperties.SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
							{
								ULS.SendExceptionTag(23454020U, ULSCat.msoulscat_WSS_Workflow, ex);
							}
						}
					}
				}
				this.ExtendedProperties[spfield.Id] = value;
				return;
			}
			this.ExtendedProperties[key] = value;
		}

		// Token: 0x06017070 RID: 94320 RVA: 0x008C8C84 File Offset: 0x008C6E84
		internal SPWorkflowTaskProperties(SPListItem task, SPItemEventDataCollection eventprops, XmlDocument xdExtraProps)
		{
			this.m_ExtendedProperties = new Hashtable();
			foreach (object obj in eventprops.Properties.Keys)
			{
				if (obj is string)
				{
					this.SetExtendedProperty(task, (string)obj, eventprops.Properties[obj]);
				}
				else if (obj is Guid)
				{
					this.ExtendedProperties[obj] = eventprops.Properties[obj];
				}
			}
			if (eventprops["ID"] != null)
			{
				this.ExtendedProperties[SPBuiltInFieldId.ID] = eventprops["ID"];
			}
			foreach (object obj2 in eventprops.ChangedProperties.Keys)
			{
				if (obj2 is string)
				{
					this.SetExtendedProperty(task, (string)obj2, eventprops.ChangedProperties[obj2]);
				}
				else if (obj2 is Guid)
				{
					this.ExtendedProperties[obj2] = eventprops.Properties[obj2];
				}
			}
			this.Initialize(task, xdExtraProps);
		}

		// Token: 0x06017071 RID: 94321 RVA: 0x008C8DF8 File Offset: 0x008C6FF8
		private void Initialize(SPListItem task, XmlDocument xd)
		{
			if (xd != null && xd.FirstChild != null)
			{
				XmlNode firstChild = xd.FirstChild;
				foreach (object obj in firstChild.Attributes)
				{
					XmlAttribute xmlAttribute = (XmlAttribute)obj;
					string text = xmlAttribute.LocalName.Substring(4);
					this.SetExtendedProperty(task, text, xmlAttribute.Value);
				}
			}
		}

		// Token: 0x06017072 RID: 94322 RVA: 0x008C8E7C File Offset: 0x008C707C
		private static DateTime GetDateFromProperties(Hashtable props, object key)
		{
			DateTime dateTime = DateTime.MinValue;
			if (props.ContainsKey(key))
			{
				object obj = props[key];
				if (obj is DateTime)
				{
					dateTime = (DateTime)obj;
				}
				else
				{
					string text = (string)obj;
					if (!string.IsNullOrEmpty(text))
					{
						dateTime = DateTime.Parse(text, CultureInfo.InvariantCulture);
					}
				}
			}
			return dateTime;
		}

		// Token: 0x17006E53 RID: 28243
		// (get) Token: 0x06017073 RID: 94323 RVA: 0x008C8ED0 File Offset: 0x008C70D0
		// (set) Token: 0x06017074 RID: 94324 RVA: 0x008C8F68 File Offset: 0x008C7168
		public int TaskType
		{
			get
			{
				if (!this.ExtendedProperties.ContainsKey(SPBuiltInFieldId.TaskType) || this.ExtendedProperties[SPBuiltInFieldId.TaskType] == null)
				{
					return 0;
				}
				if (this.ExtendedProperties[SPBuiltInFieldId.TaskType] is string)
				{
					return int.Parse((string)this.ExtendedProperties[SPBuiltInFieldId.TaskType], CultureInfo.InvariantCulture);
				}
				return (int)this.ExtendedProperties[SPBuiltInFieldId.TaskType];
			}
			set
			{
				this.ExtendedProperties[SPBuiltInFieldId.TaskType] = value;
			}
		}

		// Token: 0x17006E54 RID: 28244
		// (get) Token: 0x06017075 RID: 94325 RVA: 0x008C8F85 File Offset: 0x008C7185
		// (set) Token: 0x06017076 RID: 94326 RVA: 0x008C8F9C File Offset: 0x008C719C
		public DateTime StartDate
		{
			get
			{
				return SPWorkflowTaskProperties.GetDateFromProperties(this.ExtendedProperties, SPBuiltInFieldId.StartDate);
			}
			set
			{
				this.ExtendedProperties[SPBuiltInFieldId.StartDate] = value;
			}
		}

		// Token: 0x17006E55 RID: 28245
		// (get) Token: 0x06017077 RID: 94327 RVA: 0x008C8FB9 File Offset: 0x008C71B9
		// (set) Token: 0x06017078 RID: 94328 RVA: 0x008C8FD0 File Offset: 0x008C71D0
		public DateTime DueDate
		{
			get
			{
				return SPWorkflowTaskProperties.GetDateFromProperties(this.ExtendedProperties, SPBuiltInFieldId.TaskDueDate);
			}
			set
			{
				if (value != DateTime.MinValue)
				{
					this.ExtendedProperties[SPBuiltInFieldId.TaskDueDate] = value;
				}
			}
		}

		// Token: 0x17006E56 RID: 28246
		// (get) Token: 0x06017079 RID: 94329 RVA: 0x008C8FFA File Offset: 0x008C71FA
		// (set) Token: 0x0601707A RID: 94330 RVA: 0x008C9016 File Offset: 0x008C7216
		public string AssignedTo
		{
			get
			{
				return (string)this.ExtendedProperties[SPBuiltInFieldId.AssignedTo];
			}
			set
			{
				this.ExtendedProperties[SPBuiltInFieldId.AssignedTo] = value;
			}
		}

		// Token: 0x17006E57 RID: 28247
		// (get) Token: 0x0601707B RID: 94331 RVA: 0x008C902E File Offset: 0x008C722E
		// (set) Token: 0x0601707C RID: 94332 RVA: 0x008C904A File Offset: 0x008C724A
		public string Description
		{
			get
			{
				return (string)this.ExtendedProperties[SPBuiltInFieldId.Body];
			}
			set
			{
				this.ExtendedProperties[SPBuiltInFieldId.Body] = value;
			}
		}

		// Token: 0x17006E58 RID: 28248
		// (get) Token: 0x0601707D RID: 94333 RVA: 0x008C9062 File Offset: 0x008C7262
		// (set) Token: 0x0601707E RID: 94334 RVA: 0x008C907E File Offset: 0x008C727E
		public string Title
		{
			get
			{
				return (string)this.ExtendedProperties[SPBuiltInFieldId.Title];
			}
			set
			{
				this.ExtendedProperties[SPBuiltInFieldId.Title] = value;
			}
		}

		// Token: 0x17006E59 RID: 28249
		// (get) Token: 0x0601707F RID: 94335 RVA: 0x008C9096 File Offset: 0x008C7296
		// (set) Token: 0x06017080 RID: 94336 RVA: 0x008C90B2 File Offset: 0x008C72B2
		public string OnBehalfEmail
		{
			get
			{
				return (string)this.ExtendedProperties[SPBuiltInFieldId.OffsiteParticipant];
			}
			set
			{
				if (value != null && value.Length > 255)
				{
					throw new ArgumentException();
				}
				this.ExtendedProperties[SPBuiltInFieldId.OffsiteParticipant] = value;
			}
		}

		// Token: 0x17006E5A RID: 28250
		// (get) Token: 0x06017081 RID: 94337 RVA: 0x008C90E0 File Offset: 0x008C72E0
		// (set) Token: 0x06017082 RID: 94338 RVA: 0x008C90FC File Offset: 0x008C72FC
		public string OnBehalfReason
		{
			get
			{
				return (string)this.ExtendedProperties[SPBuiltInFieldId.OffsiteParticipantReason];
			}
			set
			{
				if (value != null && value.Length > 255)
				{
					throw new ArgumentException();
				}
				this.ExtendedProperties[SPBuiltInFieldId.OffsiteParticipantReason] = value;
			}
		}

		// Token: 0x17006E5B RID: 28251
		// (get) Token: 0x06017083 RID: 94339 RVA: 0x008C912A File Offset: 0x008C732A
		// (set) Token: 0x06017084 RID: 94340 RVA: 0x008C915F File Offset: 0x008C735F
		public bool SendEmailNotification
		{
			get
			{
				return this.ExtendedProperties[SPBuiltInFieldId.SendEmailNotification] == null || (bool)this.ExtendedProperties[SPBuiltInFieldId.SendEmailNotification];
			}
			set
			{
				this.ExtendedProperties[SPBuiltInFieldId.SendEmailNotification] = value;
			}
		}

		// Token: 0x17006E5C RID: 28252
		// (get) Token: 0x06017085 RID: 94341 RVA: 0x008C917C File Offset: 0x008C737C
		// (set) Token: 0x06017086 RID: 94342 RVA: 0x008C9198 File Offset: 0x008C7398
		public string EmailBody
		{
			get
			{
				return (string)this.ExtendedProperties[SPBuiltInFieldId.EmailBody];
			}
			set
			{
				this.ExtendedProperties[SPBuiltInFieldId.EmailBody] = value;
			}
		}

		// Token: 0x17006E5D RID: 28253
		// (get) Token: 0x06017087 RID: 94343 RVA: 0x008C91B0 File Offset: 0x008C73B0
		// (set) Token: 0x06017088 RID: 94344 RVA: 0x008C91E5 File Offset: 0x008C73E5
		public bool HasCustomEmailBody
		{
			get
			{
				return this.ExtendedProperties[SPBuiltInFieldId.HasCustomEmailBody] != null && (bool)this.ExtendedProperties[SPBuiltInFieldId.HasCustomEmailBody];
			}
			set
			{
				this.ExtendedProperties[SPBuiltInFieldId.HasCustomEmailBody] = value;
			}
		}

		// Token: 0x17006E5E RID: 28254
		// (get) Token: 0x06017089 RID: 94345 RVA: 0x008C9204 File Offset: 0x008C7404
		// (set) Token: 0x0601708A RID: 94346 RVA: 0x008C9289 File Offset: 0x008C7489
		public float PercentComplete
		{
			get
			{
				if (this.ExtendedProperties[SPBuiltInFieldId.PercentComplete] == null)
				{
					return 0f;
				}
				if (this.ExtendedProperties[SPBuiltInFieldId.PercentComplete] is string)
				{
					return float.Parse((string)this.ExtendedProperties[SPBuiltInFieldId.PercentComplete], CultureInfo.InvariantCulture);
				}
				return (float)this.ExtendedProperties[SPBuiltInFieldId.PercentComplete];
			}
			set
			{
				this.ExtendedProperties[SPBuiltInFieldId.PercentComplete] = value;
			}
		}

		// Token: 0x17006E5F RID: 28255
		// (get) Token: 0x0601708B RID: 94347 RVA: 0x008C92A6 File Offset: 0x008C74A6
		// (set) Token: 0x0601708C RID: 94348 RVA: 0x008C92DB File Offset: 0x008C74DB
		public int TaskItemId
		{
			get
			{
				if (this.ExtendedProperties[SPBuiltInFieldId.ID] == null)
				{
					return -1;
				}
				return (int)this.ExtendedProperties[SPBuiltInFieldId.ID];
			}
			set
			{
				this.ExtendedProperties[SPBuiltInFieldId.ID] = value;
			}
		}

		// Token: 0x17006E60 RID: 28256
		// (get) Token: 0x0601708D RID: 94349 RVA: 0x008C92F8 File Offset: 0x008C74F8
		public Hashtable ExtendedProperties
		{
			get
			{
				return this.m_ExtendedProperties;
			}
		}

		// Token: 0x0400EF51 RID: 61265
		private static readonly Guid SharePoint2010WorkflowLoggingKillswitch = new Guid("606E7305-FCBE-4515-8F56-E151398E6D7C");

		// Token: 0x0400EF52 RID: 61266
		[Persisted]
		private Hashtable m_ExtendedProperties = new Hashtable();
	}
}
