using System;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

internal class PcsSessionInfo : IBinaryWritable
{
	private static readonly int SizeOfGuid = Marshal.SizeOf(typeof(Guid));

	private PcsSessionData m_sessionData;

	private Guid m_serverUid;

	private static string _sessionIdForInitialView = null;

	public PcsSessionData SessionData => m_sessionData;

	public Guid ServerUid => m_serverUid;

	public static string SessionIdForInitialView
	{
		get
		{
			if (_sessionIdForInitialView == null)
			{
				PcsSessionData sessionData = new PcsSessionData(Guid.Empty, Guid.Empty, Guid.Empty, Guid.Empty);
				PcsSessionInfo pcsSessionInfo = new PcsSessionInfo(sessionData, Guid.Empty);
				_sessionIdForInitialView = pcsSessionInfo.Serialize();
			}
			return _sessionIdForInitialView;
		}
	}

	public PcsSessionInfo(string SessionIdToken)
	{
		Deserialize(SessionIdToken);
	}

	public PcsSessionInfo(PcsSessionData sessionData, Guid serverUid)
	{
		PcsUtility.ValidateArgument(sessionData, "sessionId");
		m_sessionData = sessionData;
		m_serverUid = serverUid;
	}

	public string Serialize()
	{
		using MemoryStream memoryStream = new MemoryStream();
		using (BinaryWriter binaryWriter = new BinaryWriter(memoryStream))
		{
			binaryWriter.Write(m_sessionData.SiteUid.ToByteArray());
			binaryWriter.Write(m_sessionData.ProjectUid.ToByteArray());
			binaryWriter.Write(m_sessionData.UserUid.ToByteArray());
			binaryWriter.Write(m_sessionData.TrackingUid.ToByteArray());
			binaryWriter.Write(m_serverUid.ToByteArray());
		}
		return System.Convert.ToBase64String(memoryStream.ToArray());
	}

	public void Deserialize(string EncodedId)
	{
		if (string.IsNullOrEmpty(EncodedId))
		{
			throw new ArgumentException("Encoded session cannot be empty", "EncodedId");
		}
		EncodedId = EncodedId.Replace(' ', '+');
		byte[] buffer = System.Convert.FromBase64String(EncodedId);
		using MemoryStream input = new MemoryStream(buffer);
		using BinaryReader binaryReader = new BinaryReader(input);
		Guid siteUid = new Guid(binaryReader.ReadBytes(SizeOfGuid));
		Guid projectUid = new Guid(binaryReader.ReadBytes(SizeOfGuid));
		Guid userUid = new Guid(binaryReader.ReadBytes(SizeOfGuid));
		Guid trackingUid = new Guid(binaryReader.ReadBytes(SizeOfGuid));
		m_sessionData = new PcsSessionData(siteUid, projectUid, userUid, trackingUid);
		m_serverUid = new Guid(binaryReader.ReadBytes(SizeOfGuid));
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "S:{0}::T:{1}::P:{2}::U:{3}", m_serverUid, m_sessionData.TrackingUid, m_sessionData.ProjectUid, m_sessionData.UserUid);
	}
}
