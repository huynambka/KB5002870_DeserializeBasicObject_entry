using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "ListDataValidationExceptionValue", ServerTypeId = "356fe248-721a-4adf-af96-20822bc5476e", ValueObject = true)]
[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPListDataValidationException : SPException
{
	[ClientCallableType(Name = "ListDataValidationType")]
	public enum SPValidationType
	{
		UserFormulaField,
		UserFormulaItem,
		RequiredField,
		ChoiceField,
		MinMaxField,
		TextField
	}

	[ClientCallableType(Name = "ListDataValidationFailureReason")]
	public enum SPReason
	{
		DataFailure,
		FormulaError
	}

	private enum ValidationResultColumn
	{
		Name,
		Message,
		ValidationFlags
	}

	[ClientCallableType(Name = "ListDataValidationFailure", ServerTypeId = "6e0bc783-53a2-4506-827f-135040524794", ValueObject = true)]
	public class SPFailure
	{
		private SPValidationType m_validationType;

		private string m_name;

		private string m_displayName;

		private SPReason m_reason;

		private string m_message;

		[ClientCallable]
		public SPValidationType ValidationType => m_validationType;

		[ClientCallable]
		public SPReason Reason => m_reason;

		[ClientCallable]
		public string Name => m_name;

		[ClientCallable]
		public string DisplayName => m_displayName;

		[ClientCallable]
		public string Message => m_message;

		internal SPFailure(SPValidationType validationType, SPReason reason, string name, string displayName, string message)
		{
			m_validationType = validationType;
			m_name = name;
			m_displayName = displayName;
			m_reason = reason;
			m_message = message;
		}
	}

	private const uint FlagMaskValidationType = 15u;

	private const uint FlagMaskFailureReason = 240u;

	private const string FieldFailuresSerializationName = "spldvFieldFailures";

	private const string ItemFailureSerializationName = "spldvItemFailure";

	private SPFailure[] m_fieldFailures;

	private SPFailure m_itemFailure;

	public ICollection<SPFailure> FieldFailures => m_fieldFailures;

	[ClientCallable(Name = "FieldFailures")]
	internal IList<SPFailure> FieldFailures_Client => m_fieldFailures;

	[ClientCallable]
	public SPFailure ItemFailure => m_itemFailure;

	protected SPListDataValidationException(SerializationInfo serializationInfo, StreamingContext context)
		: base(serializationInfo, context)
	{
		m_fieldFailures = (SPFailure[])serializationInfo.GetValue("spldvFieldFailures", typeof(SPFailure[]));
		m_itemFailure = (SPFailure)serializationInfo.GetValue("spldvItemFailure", typeof(SPFailure));
	}

	internal SPListDataValidationException(SPList list, int errorCode, object[,] failureInfo)
		: base(SPResource.GetString("ListDataValidationFailed"), errorCode)
	{
		CreateValidationFailuresFromCallbackData(list, failureInfo);
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void GetObjectData(SerializationInfo serializationInfo, StreamingContext context)
	{
		if (serializationInfo == null)
		{
			throw new ArgumentNullException("serializationInfo");
		}
		base.GetObjectData(serializationInfo, context);
		serializationInfo.AddValue("spldvFieldFailures", m_fieldFailures, typeof(SPFailure[]));
		serializationInfo.AddValue("spldvItemFailure", m_itemFailure, typeof(SPFailure));
	}

	private static SPValidationType GetValidationType(uint flags)
	{
		return (SPValidationType)(0xF & flags);
	}

	private static SPReason GetFailureReason(uint flags)
	{
		return (SPReason)((0xF0 & flags) >> 4);
	}

	private static bool IsFieldValidationFailure(SPValidationType type)
	{
		switch (type)
		{
		case SPValidationType.UserFormulaField:
		case SPValidationType.RequiredField:
		case SPValidationType.ChoiceField:
		case SPValidationType.MinMaxField:
		case SPValidationType.TextField:
			return true;
		default:
			return false;
		}
	}

	internal void CreateValidationFailuresFromCallbackData(SPList list, object[,] failureInfo)
	{
		int num = 0;
		int i = 0;
		int num2 = 0;
		int num3 = 0;
		SPFieldCollection fields = list.Fields;
		if (failureInfo == null || failureInfo.Rank != 2)
		{
			return;
		}
		num = failureInfo.GetLength(0);
		if (num != 3)
		{
			return;
		}
		for (; i < failureInfo.GetLength(1) && failureInfo[2, i] != null; i++)
		{
			uint flags = (uint)failureInfo[2, i];
			if (IsFieldValidationFailure(GetValidationType(flags)))
			{
				num2++;
			}
		}
		if (i == 0)
		{
			return;
		}
		if (num2 > 0)
		{
			m_fieldFailures = new SPFailure[num2];
		}
		for (int j = 0; j < i; j++)
		{
			string text = failureInfo[0, j] as string;
			string message = failureInfo[1, j] as string;
			uint flags = (uint)failureInfo[2, j];
			SPReason failureReason = GetFailureReason(flags);
			SPValidationType validationType = GetValidationType(flags);
			if (IsFieldValidationFailure(validationType))
			{
				string displayName;
				try
				{
					SPField fieldByInternalName = fields.GetFieldByInternalName(text);
					displayName = fieldByInternalName.Title;
				}
				catch (ArgumentException)
				{
					displayName = null;
				}
				m_fieldFailures[num3++] = new SPFailure(validationType, failureReason, text, displayName, message);
			}
			else
			{
				ULS.ShipAssertTag(942699314u, ULSCat.msoulscat_WSS_General, null == m_itemFailure, "There can be only a single item validation failure.");
				string displayName = list.Title;
				m_itemFailure = new SPFailure(validationType, failureReason, text, displayName, message);
			}
		}
	}
}
