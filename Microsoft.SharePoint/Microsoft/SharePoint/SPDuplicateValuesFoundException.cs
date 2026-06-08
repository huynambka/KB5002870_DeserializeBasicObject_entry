using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x0200139C RID: 5020
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public class SPDuplicateValuesFoundException : SPException
	{
		// Token: 0x0600C90C RID: 51468 RVA: 0x00506D51 File Offset: 0x00504F51
		public SPDuplicateValuesFoundException()
		{
		}

		// Token: 0x0600C90D RID: 51469 RVA: 0x00506D59 File Offset: 0x00504F59
		public SPDuplicateValuesFoundException(string message)
			: base(message)
		{
		}

		// Token: 0x0600C90E RID: 51470 RVA: 0x00506D62 File Offset: 0x00504F62
		public SPDuplicateValuesFoundException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x17003CDB RID: 15579
		// (get) Token: 0x0600C90F RID: 51471 RVA: 0x00506D6C File Offset: 0x00504F6C
		public IList<Guid> UniqueFieldsWithDuplicateValues
		{
			get
			{
				if (this.m_uniqueFieldsInformation == null)
				{
					throw new InvalidOperationException();
				}
				return this.m_uniqueFieldsInformation.FieldsWithInvalidValues;
			}
		}

		// Token: 0x0600C910 RID: 51472 RVA: 0x00506D87 File Offset: 0x00504F87
		internal SPDuplicateValuesFoundException(int errorCode, SPDuplicateValuesFoundException.SPUniqueFieldsInformation uniqueFieldsInformation)
			: base(uniqueFieldsInformation.ErrorMessage)
		{
			this.m_uniqueFieldsInformation = uniqueFieldsInformation;
			base.HResult = errorCode;
		}

		// Token: 0x0600C911 RID: 51473 RVA: 0x00506DA3 File Offset: 0x00504FA3
		protected SPDuplicateValuesFoundException(SerializationInfo si, StreamingContext context)
			: base(si, context)
		{
			if (si != null)
			{
				this.m_uniqueFieldsInformation = (SPDuplicateValuesFoundException.SPUniqueFieldsInformation)si.GetValue("UniqueFieldFailures", typeof(SPDuplicateValuesFoundException.SPUniqueFieldsInformation));
			}
		}

		// Token: 0x0600C912 RID: 51474 RVA: 0x00506DD0 File Offset: 0x00504FD0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public override void GetObjectData(SerializationInfo si, StreamingContext context)
		{
			if (si == null)
			{
				throw new ArgumentNullException("si");
			}
			base.GetObjectData(si, context);
			si.AddValue("UniqueFieldFailures", this.m_uniqueFieldsInformation, typeof(SPDuplicateValuesFoundException.SPUniqueFieldsInformation));
		}

		// Token: 0x040081E0 RID: 33248
		private const string UniqueFieldFailuresSerializationName = "UniqueFieldFailures";

		// Token: 0x040081E1 RID: 33249
		private SPDuplicateValuesFoundException.SPUniqueFieldsInformation m_uniqueFieldsInformation;

		// Token: 0x0200139D RID: 5021
		[Serializable]
		internal class SPUniqueFieldsInformation : SPInvalidFieldsInformation
		{
			// Token: 0x0600C913 RID: 51475 RVA: 0x00506E04 File Offset: 0x00505004
			internal static SPDuplicateValuesFoundException.SPUniqueFieldsInformation DeserializeFromSafeArray(SPList parentList, object[,] failureInfo)
			{
				SPDuplicateValuesFoundException.SPUniqueFieldsInformation spuniqueFieldsInformation = new SPDuplicateValuesFoundException.SPUniqueFieldsInformation();
				return (SPDuplicateValuesFoundException.SPUniqueFieldsInformation)SPInvalidFieldsInformation.DeserializeFromSafeArray(spuniqueFieldsInformation, parentList, failureInfo, "HasDuplicatesExceptionErrorMessage");
			}
		}
	}
}
