using System;
using System.IO;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Administration;

internal class PidKey
{
	private static class NativeMethods
	{
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		internal struct SETUP_LIC_DATA
		{
			public string ProductKey;

			public string PidTemplate;

			public IntPtr DigitalPid;

			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 24)]
			public string Pid;

			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)]
			public string Acid;

			public uint ChannelId;

			public uint GroupId;

			[MarshalAs(UnmanagedType.Bool)]
			public bool Ccp;

			[MarshalAs(UnmanagedType.Bool)]
			public bool Oem;

			[MarshalAs(UnmanagedType.Bool)]
			public bool SupportsBypass;

			public uint TrialType;

			public sbyte LicType;

			public uint PriviligesCount;

			public IntPtr Priviliges;

			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
			public string EditionId;
		}

		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
		public struct DigitalPid
		{
			private uint dwLength;

			private ushort wVersionMajor;

			private ushort wVersionMinor;

			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)]
			private string szPid2Ex;

			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)]
			private string szSku;

			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 8)]
			private string szOemId;

			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
			private string szEditionId;

			private byte bIsUpgrade;

			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 7)]
			private byte[] abReserved;

			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
			private byte[] abCdKey;

			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
			private byte[] abCdKeySHA256Hash;

			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
			private byte[] abSHA256Hash;

			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)]
			private string szPartNumber;

			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)]
			private string szProductKeyType;

			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)]
			private string szEulaType;
		}

		private const string NativeDll = "SetupLic.dll";

		[DllImport("SetupLic.dll", CharSet = CharSet.Unicode)]
		public static extern uint CrackCDKey(ref SETUP_LIC_DATA pSetupLicData, string pKeyConfigFilePath, string pPidGenXPath);
	}

	private string m_PathToPKeyConfigFile;

	private string m_PidKey;

	private string m_PidTemplate;

	private NativeMethods.SETUP_LIC_DATA m_SetupLicData;

	private bool m_IsValid;

	internal Guid Acid
	{
		get
		{
			Guid result = Guid.Empty;
			if (m_IsValid)
			{
				result = new Guid(m_SetupLicData.Acid);
			}
			return result;
		}
	}

	internal bool IsValid => m_IsValid;

	internal PidKey(string pidKey, string pidKeyTemplate, string pathToPKeyConfigFile)
	{
		if (string.IsNullOrEmpty(pathToPKeyConfigFile))
		{
			throw new ArgumentNullException("pathToPKeyConfigFile");
		}
		if (string.IsNullOrEmpty(pidKey))
		{
			throw new ArgumentNullException("pidKey");
		}
		if (string.IsNullOrEmpty(pidKeyTemplate))
		{
			throw new ArgumentNullException("pidKeyTemplate");
		}
		if (!File.Exists(pathToPKeyConfigFile))
		{
			throw new FileNotFoundException();
		}
		m_PidKey = pidKey;
		m_PidTemplate = pidKeyTemplate;
		m_PathToPKeyConfigFile = pathToPKeyConfigFile;
	}

	internal uint Validate()
	{
		m_SetupLicData = default(NativeMethods.SETUP_LIC_DATA);
		m_SetupLicData.ProductKey = m_PidKey;
		m_SetupLicData.PidTemplate = m_PidTemplate;
		string directoryName = Path.GetDirectoryName(m_PathToPKeyConfigFile);
		directoryName = Path.Combine(directoryName, "PidGenX.dll");
		uint num = NativeMethods.CrackCDKey(ref m_SetupLicData, m_PathToPKeyConfigFile, directoryName);
		if (num == 0)
		{
			m_IsValid = true;
		}
		return num;
	}
}
