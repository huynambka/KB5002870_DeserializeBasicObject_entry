using System;
using System.Globalization;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

[Serializable]
internal sealed class SolutionIdentity : IBinaryDeserializable, IBinarySerializable
{
	private string _version;

	private Guid _solutionId;

	private Guid _siteId;

	private string _serverRelativeUrl;

	private SolutionDeploymentModel _model;

	private string _fileTag;

	internal string Version => _version;

	internal Guid Id => _solutionId;

	internal string ServerRelativeUrlForIwSolution => _serverRelativeUrl;

	internal string FileTag => _fileTag;

	internal SolutionDeploymentModel Model => _model;

	internal string ClientSideId => StreamUtils.SerializeObjectsToBase32String(delegate(EnhancedBinaryWriter writer)
	{
		Serialize(writer);
	});

	internal string DisplayValue => Model switch
	{
		SolutionDeploymentModel.Admin => string.Format(CultureInfo.InvariantCulture, "Admin:{0}, version:{1}", new object[2] { _solutionId, _version }), 
		SolutionDeploymentModel.IW => string.Format(CultureInfo.InvariantCulture, "IW:{0}, tag:{1}", new object[2] { _serverRelativeUrl, _fileTag }), 
		_ => string.Format(CultureInfo.InvariantCulture, "None:{0}", new object[1] { _solutionId }), 
	};

	internal SolutionIdentity()
	{
		_version = string.Empty;
		_solutionId = Guid.Empty;
		_siteId = Guid.Empty;
		_serverRelativeUrl = string.Empty;
		_model = SolutionDeploymentModel.None;
	}

	internal SolutionIdentity(string clientId)
	{
		InitFromClientId(clientId);
	}

	internal static SolutionIdentity CreateAdminDeployed(FormTemplate template, string version)
	{
		return new SolutionIdentity(template, version);
	}

	internal static SolutionIdentity CreateIWDeployed(SPFile file)
	{
		return new SolutionIdentity(file, SolutionDeploymentModel.IW);
	}

	internal static SolutionIdentity CreateNonActivated(SPFile file)
	{
		return new SolutionIdentity(file, SolutionDeploymentModel.None);
	}

	private SolutionIdentity(FormTemplate formTemplate, string version)
	{
		_solutionId = ((SPPersistedObject)formTemplate).Id;
		_version = version;
		_model = SolutionDeploymentModel.Admin;
	}

	private SolutionIdentity(SPFile file, SolutionDeploymentModel model)
	{
		_version = string.Empty;
		_siteId = file.Web.Site.ID;
		_serverRelativeUrl = file.ServerRelativeUrl;
		_fileTag = NonAdminSolution.GetFileTag(file);
		_model = model;
	}

	private void InitFromClientId(string clientId)
	{
		try
		{
			if (string.IsNullOrEmpty(clientId))
			{
				throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ServerGenericError);
			}
			StreamUtils.DeserializeObjectsFromBase32String(clientId, delegate(EnhancedBinaryReader reader)
			{
				Deserialize(reader);
			});
		}
		catch
		{
			ULS.SendTraceTag(1831954295u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.High, "Can't parse solution ID:{0}", clientId);
			throw;
		}
	}

	public override string ToString()
	{
		return DisplayValue;
	}

	public override bool Equals(object obj)
	{
		if (obj == this)
		{
			return true;
		}
		if (obj is SolutionIdentity solutionIdentity)
		{
			if (solutionIdentity._model == _model && solutionIdentity._solutionId == _solutionId && solutionIdentity._version == _version && solutionIdentity._siteId == _siteId && solutionIdentity._serverRelativeUrl == _serverRelativeUrl)
			{
				return solutionIdentity._fileTag == _fileTag;
			}
			return false;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return ClientSideId.GetHashCode();
	}

	internal bool Matches(SPFile originalFile)
	{
		if (Model == SolutionDeploymentModel.IW)
		{
			string fileTag = NonAdminSolution.GetFileTag(originalFile);
			return fileTag.Equals(_fileTag, StringComparison.Ordinal);
		}
		return false;
	}

	public void Deserialize(EnhancedBinaryReader reader)
	{
		_model = (SolutionDeploymentModel)reader.ReadCompressedInt();
		switch (_model)
		{
		case SolutionDeploymentModel.Admin:
			_solutionId = reader.ReadGuid();
			_version = reader.ReadStringOrNull();
			break;
		case SolutionDeploymentModel.IW:
			_siteId = reader.ReadGuid();
			_serverRelativeUrl = reader.ReadString();
			_fileTag = reader.ReadString();
			break;
		default:
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ServerGenericError);
		case SolutionDeploymentModel.None:
			break;
		}
	}

	public void Serialize(EnhancedBinaryWriter writer)
	{
		writer.WriteCompressedInt((int)_model);
		switch (_model)
		{
		case SolutionDeploymentModel.Admin:
			writer.Write(_solutionId);
			writer.WriteStringOrNull(_version);
			break;
		case SolutionDeploymentModel.IW:
			writer.Write(_siteId);
			writer.Write(_serverRelativeUrl);
			writer.Write(_fileTag);
			break;
		case SolutionDeploymentModel.None:
			break;
		}
	}
}
