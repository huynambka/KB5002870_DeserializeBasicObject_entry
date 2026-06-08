using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPInvalidLookupValuesException : SPException
{
	[Serializable]
	internal class SPInvalidLookupFieldsInformation : SPInvalidFieldsInformation
	{
		internal static SPInvalidLookupFieldsInformation DeserializeFromSafeArray(SPList parentList, object[,] failureInfo)
		{
			SPInvalidLookupFieldsInformation invalidFieldsInfo = new SPInvalidLookupFieldsInformation();
			return (SPInvalidLookupFieldsInformation)SPInvalidFieldsInformation.DeserializeFromSafeArray(invalidFieldsInfo, parentList, failureInfo, "HasInvalidLookupValuesExceptionErrorMessage");
		}
	}

	private const string InvalidLookupValuesFailuresSerializationName = "InvalidLookupValues";

	private SPInvalidLookupFieldsInformation m_invalidLookupFieldsInformation;

	public IList<Guid> LookupFieldsWithInvalidValues
	{
		get
		{
			if (m_invalidLookupFieldsInformation == null)
			{
				throw new InvalidOperationException();
			}
			return m_invalidLookupFieldsInformation.FieldsWithInvalidValues;
		}
	}

	public SPInvalidLookupValuesException()
	{
	}

	public SPInvalidLookupValuesException(string message)
		: base(message)
	{
	}

	public SPInvalidLookupValuesException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	internal SPInvalidLookupValuesException(int errorCode, SPInvalidLookupFieldsInformation invalidLookupValuesInformation)
		: base(invalidLookupValuesInformation.ErrorMessage)
	{
		m_invalidLookupFieldsInformation = invalidLookupValuesInformation;
		base.HResult = errorCode;
	}

	protected SPInvalidLookupValuesException(SerializationInfo si, StreamingContext context)
		: base(si, context)
	{
		if (si != null)
		{
			m_invalidLookupFieldsInformation = (SPInvalidLookupFieldsInformation)si.GetValue("InvalidLookupValues", typeof(SPInvalidLookupFieldsInformation));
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
		si.AddValue("InvalidLookupValues", m_invalidLookupFieldsInformation, typeof(SPInvalidLookupFieldsInformation));
	}
}
