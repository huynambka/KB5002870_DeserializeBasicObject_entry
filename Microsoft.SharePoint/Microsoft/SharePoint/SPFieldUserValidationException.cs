using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint
{
	// Token: 0x0200139F RID: 5023
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public class SPFieldUserValidationException : SPFieldValidationException
	{
		// Token: 0x0600C91A RID: 51482 RVA: 0x00506E66 File Offset: 0x00505066
		public SPFieldUserValidationException(string message, List<PickerEntity> entities)
			: base(message)
		{
			this.m_entities = entities;
		}

		// Token: 0x0600C91B RID: 51483 RVA: 0x00506E76 File Offset: 0x00505076
		public SPFieldUserValidationException()
		{
		}

		// Token: 0x0600C91C RID: 51484 RVA: 0x00506E7E File Offset: 0x0050507E
		public SPFieldUserValidationException(string message)
			: base(message)
		{
		}

		// Token: 0x0600C91D RID: 51485 RVA: 0x00506E87 File Offset: 0x00505087
		public SPFieldUserValidationException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x0600C91E RID: 51486 RVA: 0x00506E91 File Offset: 0x00505091
		protected SPFieldUserValidationException(SerializationInfo serializationInfo, StreamingContext context)
			: base(serializationInfo, context)
		{
			this.m_entities = (List<PickerEntity>)serializationInfo.GetValue("Entities", typeof(List<PickerEntity>));
		}

		// Token: 0x0600C91F RID: 51487 RVA: 0x00506EBB File Offset: 0x005050BB
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public override void GetObjectData(SerializationInfo si, StreamingContext context)
		{
			if (si == null)
			{
				throw new ArgumentNullException("si");
			}
			base.GetObjectData(si, context);
			si.AddValue("Entities", this.Entities, typeof(List<PickerEntity>));
		}

		// Token: 0x17003CDC RID: 15580
		// (get) Token: 0x0600C920 RID: 51488 RVA: 0x00506EEE File Offset: 0x005050EE
		internal List<PickerEntity> Entities
		{
			get
			{
				return this.m_entities;
			}
		}

		// Token: 0x040081E2 RID: 33250
		private List<PickerEntity> m_entities;
	}
}
