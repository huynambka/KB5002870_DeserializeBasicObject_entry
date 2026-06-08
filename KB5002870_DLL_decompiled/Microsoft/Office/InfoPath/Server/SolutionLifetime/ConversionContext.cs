using System;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

[Serializable]
internal class ConversionContext : IBinarySerializable
{
	internal enum ConversionMode
	{
		Conversion,
		Verification,
		Runtime
	}

	internal const string EntityPickerClassID = "{AF339C70-E34E-4E03-B08E-42AB89EA2A0E}";

	internal const string PeoplePickerClassID = "{61E40D31-993D-4777-8FA0-19CA59B6D0BB}";

	private ConversionMode _mode;

	private bool _useSeparateAppDomain;

	private ConverterLog _converterLog;

	private SolutionInformation _information;

	internal SolutionInformation Information => _information;

	internal ConverterLog ConverterLog
	{
		get
		{
			return _converterLog;
		}
		set
		{
			_converterLog = value;
		}
	}

	internal virtual bool DesignChecking => false;

	internal ConversionMode Mode => _mode;

	internal virtual bool UseSeparateAppDomain => _useSeparateAppDomain;

	internal virtual bool DeployInPartialTrust => false;

	protected ConversionContext(ConversionMode mode)
	{
		_mode = mode;
		_converterLog = new ConverterLog();
	}

	internal virtual void OnAfterSolutionInformationParse(SolutionInformation information)
	{
		if (information.Name == null)
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ActivationErrorOMErrorNoUrn);
		}
		_information = information;
		_useSeparateAppDomain = information.ClrVersion != ClrVersion.None;
		if (information.MinimalClientToOpen == ClientVersion.InfoPathFuture)
		{
			ConverterLog.Add(ConverterLogId.ConverterXsnAuthoredByLaterVersion, ConverterLogLocation.NoInformation());
		}
		else if (information.TrustLevel == "restricted")
		{
			ConverterLog.Add(ConverterLogId.ConverterRestrictedNotSupported, ConverterLogLocation.NoInformation());
		}
	}

	internal virtual void OnBeforeComponentsParse(Solution solution)
	{
	}

	internal virtual void OnComponentParsed(Solution solution, ISolutionComponent component)
	{
	}

	internal virtual void OnAfterComponentsParse(Solution solution)
	{
	}

	internal virtual void OnPostConversion(Solution solution)
	{
		CheckForListModeFlag(solution);
	}

	internal static ConversionContext RuntimeSerializationContext()
	{
		return new ConversionContext(ConversionMode.Runtime);
	}

	internal static ConversionContext NonAdminConversionContext()
	{
		return new NonAdminConversionContext();
	}

	internal static ConversionContext AdminConversionContext()
	{
		return new ConversionContext(ConversionMode.Conversion);
	}

	internal static ConversionContext AdminVerificationContext()
	{
		return new ConversionContext(ConversionMode.Verification);
	}

	internal static ConversionContext DesignCheckerVerificationContext()
	{
		return new DesignCheckerVerificationContext();
	}

	internal static ConversionContext ListFormConversionContext(SPList list, SPContentTypeId contentTypeId)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return new ListFormConversionContext(list, contentTypeId);
	}

	internal virtual void CopyFrom(ConversionContext sourceContext)
	{
		if (this != sourceContext)
		{
			_mode = sourceContext.Mode;
			_useSeparateAppDomain = sourceContext.UseSeparateAppDomain;
			_converterLog = sourceContext.ConverterLog;
			_information = sourceContext.Information;
		}
	}

	private void CheckForListModeFlag(Solution solution)
	{
		if (solution.Information.IsListItemForm && !(solution.DataAdapters.MainQueryAdapter is IListItemDataProvider))
		{
			ULS.SendTraceTag(1831941986u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Conversion of XSN with name:{0} failed due to missing required main data adapter for list form XSN", solution.Information.Name);
			ConverterLog.Add(ConverterLogId.AdminOMErrorCorruptXsn, ConverterLogLocation.NoInformation());
		}
	}

	internal static bool ActivateInPTC(SolutionInformation information)
	{
		if (information.ClrVersion != ClrVersion.None && information.RequestedSecurityLevel == SecurityLevel.Domain)
		{
			return information.MinimalClientToOpen >= ClientVersion.InfoPath14;
		}
		return false;
	}

	internal static void CheckForPTCConversion(Solution solution, ConverterLog converterLog)
	{
		DataAdapters dataAdapters = solution.DataAdapters;
		if (dataAdapters != null)
		{
			foreach (DataAdapter item in dataAdapters)
			{
				if (item is DataAdapterEmail)
				{
					converterLog.Add(ConverterLogId.EmailAdapterInUserCodeSolution, ConverterLogLocation.NoInformation(), item.Name);
				}
				else if (item is AdapterSubmitToHost)
				{
					converterLog.Add(ConverterLogId.AdapterSubmitToHostInUserCodeSolution, ConverterLogLocation.NoInformation());
				}
				else
				{
					if (!(item is DataAdapterListDataProvider dataAdapterListDataProvider))
					{
						continue;
					}
					foreach (ListField listField in dataAdapterListDataProvider.ListFields)
					{
						ItemFieldConnector fieldConnector = ItemFieldConnector.GetFieldConnector(listField);
						if (!fieldConnector.CanUseInPTC())
						{
							converterLog.Add(ConverterLogId.ManagedMetadataFieldInUserCodeSolution, ConverterLogLocation.NoInformation(), listField.FieldInternalName, item.Name);
						}
					}
				}
			}
		}
		WebPartPromotedFields webPartFields = solution.WebPartFields;
		if (webPartFields != null && webPartFields.InputFields.Count != 0)
		{
			converterLog.Add(ConverterLogId.WebPartInputPromotedFieldsInUserCodeSolution, ConverterLogLocation.NoInformation());
		}
		Views views = solution.Views;
		if (views == null)
		{
			return;
		}
		bool flag = false;
		bool flag2 = false;
		foreach (View value in views.Values)
		{
			if (value.ViewControl != null)
			{
				foreach (CustomControlData item2 in value.CustomControlsCollection)
				{
					if (!flag && item2.Manifest.ClassId == "{AF339C70-E34E-4E03-B08E-42AB89EA2A0E}")
					{
						converterLog.Add(ConverterLogId.EntityPickerInUserCodeSolution, ConverterLogLocation.NoInformation());
						flag = true;
					}
					else if (!flag2 && item2.Manifest.ClassId == "{61E40D31-993D-4777-8FA0-19CA59B6D0BB}")
					{
						converterLog.Add(ConverterLogId.PeoplePickerControlInUserCodeSolution, ConverterLogLocation.NoInformation());
						flag2 = true;
					}
					if (flag && flag2)
					{
						break;
					}
				}
			}
			if (flag && flag2)
			{
				break;
			}
		}
	}

	public virtual void Serialize(EnhancedBinaryWriter writer)
	{
		writer.Write((int)_mode);
		writer.Write(_useSeparateAppDomain);
		writer.Write(_information);
		writer.WriteSerializable(_converterLog);
	}

	public virtual void Deserialize(EnhancedBinaryReader reader)
	{
		_mode = (ConversionMode)reader.ReadInt32();
		_useSeparateAppDomain = reader.ReadBoolean();
		_information = new SolutionInformation();
		_information.Deserialize(reader);
		_converterLog = (ConverterLog)reader.ReadSerializable();
	}
}
