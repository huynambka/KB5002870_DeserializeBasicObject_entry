using System;
using System.IO;
using System.Text;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Taxonomy.Internal;

internal sealed class AppPermission
{
	private struct AppPermissionData
	{
		public int Version;

		public bool CanAccessTermStore;

		public bool CanModifyTermStore;
	}

	private const int MaxAppDataVersion = 1;

	private readonly Encoding SerializationEncoding = Encoding.Unicode;

	private AppPermissionData data;

	public bool CanAccessTermStore => data.CanAccessTermStore;

	public bool CanModifyTermStore => data.CanModifyTermStore;

	public static AppPermission Create(bool canAccessTermStore, bool canModifyTermStore)
	{
		return new AppPermission(new AppPermissionData
		{
			Version = 1,
			CanAccessTermStore = canAccessTermStore,
			CanModifyTermStore = canModifyTermStore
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
			ULS.SendTraceTag(1946586u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Monitorable, "Ignoring exception while deserializing AppPermission. {0}", ex);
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
			appPermissionData.CanAccessTermStore = binaryReader.ReadBoolean();
			appPermissionData.CanModifyTermStore = binaryReader.ReadBoolean();
		}
		catch (EndOfStreamException innerException)
		{
			throw new InvalidOperationException(Resources.GetString("ErrorAppPermissionFailed"), innerException);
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
			binaryWriter.Write(data.CanAccessTermStore);
			binaryWriter.Write(data.CanModifyTermStore);
		}
		return memoryStream.ToArray();
	}

	private AppPermission(AppPermissionData data)
	{
		this.data = data;
	}
}
