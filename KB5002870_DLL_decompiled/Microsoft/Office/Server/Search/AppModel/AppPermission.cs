using System;
using System.IO;
using System.Text;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.AppModel;

internal sealed class AppPermission
{
	private struct AppPermissionData
	{
		public int Version;

		public bool CanQueryAsUserIgnoreAppPrincipal;
	}

	private const int MaxAppDataVersion = 1;

	private readonly Encoding SerializationEncoding = Encoding.Unicode;

	private AppPermissionData data;

	public bool CanQueryAsUserIgnoreAppPrincipal => data.CanQueryAsUserIgnoreAppPrincipal;

	public static AppPermission Create(bool canQueryAsUserIgnoreAppPrincipal)
	{
		return new AppPermission(new AppPermissionData
		{
			Version = 1,
			CanQueryAsUserIgnoreAppPrincipal = canQueryAsUserIgnoreAppPrincipal
		});
	}

	public static bool TryDeserialize(byte[] bytes, out AppPermission perm)
	{
		bool result = false;
		perm = null;
		try
		{
			perm = Deserialize(bytes);
			result = true;
		}
		catch (InvalidOperationException ex)
		{
			ULS.SendTraceTag(1713807u, ULSCat.msoulscat_SEARCH_AppModel, ULSTraceLevel.Monitorable, "Ignoring exception while deserializing AppPermission. {0}", ex);
		}
		return result;
	}

	public static AppPermission Deserialize(byte[] bytes)
	{
		AppPermissionData appPermissionData = default(AppPermissionData);
		try
		{
			MemoryStream input = new MemoryStream(bytes);
			using BinaryReader binaryReader = new BinaryReader(input);
			appPermissionData.Version = binaryReader.ReadInt32();
			appPermissionData.CanQueryAsUserIgnoreAppPrincipal = binaryReader.ReadBoolean();
		}
		catch (EndOfStreamException)
		{
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.AppModel_PermissionDataCorrupted));
		}
		return new AppPermission(appPermissionData);
	}

	public byte[] Serialize()
	{
		byte[] array = null;
		MemoryStream memoryStream = new MemoryStream();
		using (BinaryWriter binaryWriter = new BinaryWriter(memoryStream, SerializationEncoding))
		{
			binaryWriter.Write(data.Version);
			binaryWriter.Write(data.CanQueryAsUserIgnoreAppPrincipal);
		}
		return memoryStream.ToArray();
	}

	private AppPermission(AppPermissionData data)
	{
		this.data = data;
	}
}
