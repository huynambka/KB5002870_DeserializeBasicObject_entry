using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPDuplicateValuesFoundException : SPException
{
	[Serializable]
	internal class SPUniqueFieldsInformation : SPInvalidFieldsInformation
	{
		internal static SPUniqueFieldsInformation DeserializeFromSafeArray(SPList parentList, object[,] failureInfo)
		{
			SPUniqueFieldsInformation invalidFieldsInfo = new SPUniqueFieldsInformation();
			return (SPUniqueFieldsInformation)SPInvalidFieldsInformation.DeserializeFromSafeArray(invalidFieldsInfo, parentList, failureInfo, "HasDuplicatesExceptionErrorMessage");
		}
	}

	private const string UniqueFieldFailuresSerializationName = "UniqueFieldFailures";

	private SPUniqueFieldsInformation m_uniqueFieldsInformation;

	public IList<Guid> UniqueFieldsWithDuplicateValues
	{
		get
		{
			if (m_uniqueFieldsInformation == null)
			{
				throw new InvalidOperationException();
			}
			return m_uniqueFieldsInformation.FieldsWithInvalidValues;
		}
	}

	public SPDuplicateValuesFoundException()
	{
	}

	public SPDuplicateValuesFoundException(string message)
		: base(message)
	{
	}

	public SPDuplicateValuesFoundException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	internal SPDuplicateValuesFoundException(int errorCode, SPUniqueFieldsInformation uniqueFieldsInformation)
		: base(uniqueFieldsInformation.ErrorMessage)
	{
		m_uniqueFieldsInformation = uniqueFieldsInformation;
		base.HResult = errorCode;
	}

	protected SPDuplicateValuesFoundException(SerializationInfo si, StreamingContext context)
		: base(si, context)
	{
		if (si != null)
		{
			m_uniqueFieldsInformation = (SPUniqueFieldsInformation)si.GetValue("UniqueFieldFailures", typeof(SPUniqueFieldsInformation));
		}
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void GetObjectData(SerializationInfo si, StreamingContext context)
	{
		if (si == null)
		{
			throw new ArgumentNullException("si");
		}
		base.GetObjectData(si, context);
		si.AddValue("UniqueFieldFailures", m_uniqueFieldsInformation, typeof(SPUniqueFieldsInformation));
	}
}
