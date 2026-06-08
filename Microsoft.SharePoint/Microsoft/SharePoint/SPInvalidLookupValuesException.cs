using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x0200139A RID: 5018
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public class SPInvalidLookupValuesException : SPException
	{
		// Token: 0x0600C903 RID: 51459 RVA: 0x00506C71 File Offset: 0x00504E71
		public SPInvalidLookupValuesException()
		{
		}

		// Token: 0x0600C904 RID: 51460 RVA: 0x00506C79 File Offset: 0x00504E79
		public SPInvalidLookupValuesException(string message)
			: base(message)
		{
		}

		// Token: 0x0600C905 RID: 51461 RVA: 0x00506C82 File Offset: 0x00504E82
		public SPInvalidLookupValuesException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x17003CDA RID: 15578
		// (get) Token: 0x0600C906 RID: 51462 RVA: 0x00506C8C File Offset: 0x00504E8C
		public IList<Guid> LookupFieldsWithInvalidValues
		{
			get
			{
				if (this.m_invalidLookupFieldsInformation == null)
				{
					throw new InvalidOperationException();
				}
				return this.m_invalidLookupFieldsInformation.FieldsWithInvalidValues;
			}
		}

		// Token: 0x0600C907 RID: 51463 RVA: 0x00506CA7 File Offset: 0x00504EA7
		internal SPInvalidLookupValuesException(int errorCode, SPInvalidLookupValuesException.SPInvalidLookupFieldsInformation invalidLookupValuesInformation)
			: base(invalidLookupValuesInformation.ErrorMessage)
		{
			this.m_invalidLookupFieldsInformation = invalidLookupValuesInformation;
			base.HResult = errorCode;
		}

		// Token: 0x0600C908 RID: 51464 RVA: 0x00506CC3 File Offset: 0x00504EC3
		protected SPInvalidLookupValuesException(SerializationInfo si, StreamingContext context)
			: base(si, context)
		{
			if (si != null)
			{
				this.m_invalidLookupFieldsInformation = (SPInvalidLookupValuesException.SPInvalidLookupFieldsInformation)si.GetValue("InvalidLookupValues", typeof(SPInvalidLookupValuesException.SPInvalidLookupFieldsInformation));
			}
		}

		// Token: 0x0600C909 RID: 51465 RVA: 0x00506CF0 File Offset: 0x00504EF0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public override void GetObjectData(SerializationInfo si, StreamingContext context)
		{
			if (si == null)
			{
				throw new ArgumentNullException("si");
			}
			base.GetObjectData(si, context);
			si.AddValue("InvalidLookupValues", this.m_invalidLookupFieldsInformation, typeof(SPInvalidLookupValuesException.SPInvalidLookupFieldsInformation));
		}

		// Token: 0x040081DE RID: 33246
		private const string InvalidLookupValuesFailuresSerializationName = "InvalidLookupValues";

		// Token: 0x040081DF RID: 33247
		private SPInvalidLookupValuesException.SPInvalidLookupFieldsInformation m_invalidLookupFieldsInformation;

		// Token: 0x0200139B RID: 5019
		[Serializable]
		internal class SPInvalidLookupFieldsInformation : SPInvalidFieldsInformation
		{
			// Token: 0x0600C90A RID: 51466 RVA: 0x00506D24 File Offset: 0x00504F24
			internal static SPInvalidLookupValuesException.SPInvalidLookupFieldsInformation DeserializeFromSafeArray(SPList parentList, object[,] failureInfo)
			{
				SPInvalidLookupValuesException.SPInvalidLookupFieldsInformation spinvalidLookupFieldsInformation = new SPInvalidLookupValuesException.SPInvalidLookupFieldsInformation();
				return (SPInvalidLookupValuesException.SPInvalidLookupFieldsInformation)SPInvalidFieldsInformation.DeserializeFromSafeArray(spinvalidLookupFieldsInformation, parentList, failureInfo, "HasInvalidLookupValuesExceptionErrorMessage");
			}
		}
	}
}
