using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Net;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Cryptography;
using System.Security.Permissions;
using System.Text;
using System.Windows.Forms;

namespace Microsoft.PerformancePoint.Scorecards;

public class WindowsCredentialsDialog : Component
{
	private static readonly Dictionary<string, NetworkCredential> ApplicationInstanceCredentialCache = new Dictionary<string, NetworkCredential>();

	private NetworkCredential _credentials = new NetworkCredential();

	private string _caption;

	private string _confirmTarget;

	private bool _isSaveChecked;

	private string _target;

	private string _text;

	private string _windowTitle;

	private IContainer components;

	[DefaultValue(false)]
	public bool UseApplicationInstanceCredentialCache { get; set; }

	[DefaultValue(false)]
	public bool IsSaveChecked
	{
		get
		{
			return _isSaveChecked;
		}
		set
		{
			_confirmTarget = null;
			_isSaveChecked = value;
		}
	}

	[Browsable(false)]
	public SecureString SecurePassword
	{
		get
		{
			if (!string.IsNullOrEmpty(_credentials.Password))
			{
				return _credentials.SecurePassword;
			}
			return null;
		}
	}

	[Browsable(false)]
	public NetworkCredential Credentials
	{
		get
		{
			return _credentials;
		}
		private set
		{
			_credentials = value;
		}
	}

	[Browsable(false)]
	public string UserName => _credentials.UserName ?? string.Empty;

	[DefaultValue("")]
	public string Target
	{
		get
		{
			return _target ?? string.Empty;
		}
		set
		{
			_target = value;
			_confirmTarget = null;
		}
	}

	[DefaultValue("")]
	[Localizable(true)]
	public string WindowTitle
	{
		get
		{
			return _windowTitle ?? string.Empty;
		}
		set
		{
			_windowTitle = value;
		}
	}

	[DefaultValue("")]
	[Localizable(true)]
	public string MainInstruction
	{
		get
		{
			return _caption ?? string.Empty;
		}
		set
		{
			_caption = value;
		}
	}

	public string Content
	{
		get
		{
			return _text ?? string.Empty;
		}
		set
		{
			_text = value;
		}
	}

	[DefaultValue(false)]
	public bool ShowSaveCheckBox { get; set; }

	[DefaultValue(false)]
	public bool ShowUiForSavedCredentials { get; set; }

	public bool IsStoredCredential { get; private set; }

	public WindowsCredentialsDialog()
	{
		InitializeComponent();
	}

	public WindowsCredentialsDialog(IContainer container)
	{
		container?.Add(this);
		InitializeComponent();
	}

	[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public DialogResult ShowDialog()
	{
		return ShowDialog(null);
	}

	[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public DialogResult ShowDialog(IWin32Window owner)
	{
		if (string.IsNullOrEmpty(_target))
		{
			throw new CredentialException(Helper.GetString("CredentialException_TargetNotDefined", Helper.GetCurrentUICulture()));
		}
		IsStoredCredential = false;
		if (RetrieveCredentialsFromApplicationInstanceCache())
		{
			IsStoredCredential = true;
			_confirmTarget = Target;
			return DialogResult.OK;
		}
		bool storedCredentials = false;
		if (ShowSaveCheckBox && RetrieveCredentials())
		{
			IsSaveChecked = true;
			if (!ShowUiForSavedCredentials)
			{
				IsStoredCredential = true;
				_confirmTarget = Target;
				return DialogResult.OK;
			}
			storedCredentials = true;
		}
		IntPtr owner2 = owner?.Handle ?? NativeMethods.GetActiveWindow();
		if (!(NativeMethods.IsWindowsVistaOrLater ? PromptForCredentialsCredUiWin(owner2, storedCredentials) : PromptForCredentialsCredUi(owner2, storedCredentials)))
		{
			return DialogResult.Cancel;
		}
		return DialogResult.OK;
	}

	public void ConfirmCredentials(bool confirm)
	{
		if (_confirmTarget == null || _confirmTarget != Target)
		{
			throw new CredentialException(Helper.GetString("CredentialException_CannotConfirmCredentials", Helper.GetCurrentUICulture()));
		}
		_confirmTarget = null;
		if (!IsSaveChecked || !confirm)
		{
			return;
		}
		if (UseApplicationInstanceCredentialCache)
		{
			lock (ApplicationInstanceCredentialCache)
			{
				ApplicationInstanceCredentialCache[Target] = Credentials;
			}
		}
		StoreCredential(Target, Credentials);
	}

	public static void StoreCredential(string target, NetworkCredential credential)
	{
		if (string.IsNullOrEmpty(target))
		{
			throw new CredentialException(Helper.GetString("CredentialException_TargetNotDefined", Helper.GetCurrentUICulture()));
		}
		if (credential == null)
		{
			throw new ArgumentNullException("credential");
		}
		NativeMethods.CREDENTIAL credential2 = new NativeMethods.CREDENTIAL
		{
			UserName = credential.UserName,
			TargetName = target,
			Persist = NativeMethods.CredPersist.Enterprise
		};
		byte[] array = EncryptPassword(credential.Password);
		credential2.CredentialBlob = Marshal.AllocHGlobal(array.Length);
		try
		{
			Marshal.Copy(array, 0, credential2.CredentialBlob, array.Length);
			credential2.CredentialBlobSize = (uint)array.Length;
			credential2.Type = NativeMethods.CredTypes.CRED_TYPE_GENERIC;
			if (!NativeMethods.CredWrite(ref credential2, 0))
			{
				throw new CredentialException(Marshal.GetLastWin32Error());
			}
		}
		finally
		{
			Marshal.FreeCoTaskMem(credential2.CredentialBlob);
		}
	}

	public static NetworkCredential RetrieveCredential(string target)
	{
		if (string.IsNullOrEmpty(target))
		{
			throw new CredentialException(Helper.GetString("CredentialException_TargetNotDefined", Helper.GetCurrentUICulture()));
		}
		NetworkCredential networkCredential = RetrieveCredentialFromApplicationInstanceCache(target);
		if (networkCredential != null)
		{
			return networkCredential;
		}
		IntPtr credential;
		bool flag = NativeMethods.CredRead(target, NativeMethods.CredTypes.CRED_TYPE_GENERIC, 0, out credential);
		int lastWin32Error = Marshal.GetLastWin32Error();
		if (flag)
		{
			try
			{
				NativeMethods.CREDENTIAL cREDENTIAL = (NativeMethods.CREDENTIAL)Marshal.PtrToStructure(credential, typeof(NativeMethods.CREDENTIAL));
				byte[] array = new byte[cREDENTIAL.CredentialBlobSize];
				Marshal.Copy(cREDENTIAL.CredentialBlob, array, 0, array.Length);
				return new NetworkCredential(cREDENTIAL.UserName, DecryptPassword(array));
			}
			finally
			{
				NativeMethods.CredFree(credential);
			}
		}
		if (lastWin32Error == 1168)
		{
			return null;
		}
		throw new CredentialException(lastWin32Error);
	}

	public static NetworkCredential RetrieveCredentialFromApplicationInstanceCache(string target)
	{
		if (string.IsNullOrEmpty(target))
		{
			throw new CredentialException(Helper.GetString("CredentialException_TargetNotDefined", Helper.GetCurrentUICulture()));
		}
		lock (ApplicationInstanceCredentialCache)
		{
			if (ApplicationInstanceCredentialCache.TryGetValue(target, out var value))
			{
				return value;
			}
		}
		return null;
	}

	public static bool DeleteCredential(string target)
	{
		if (string.IsNullOrEmpty(target))
		{
			throw new CredentialException(Helper.GetString("CredentialException_TargetNotDefined", Helper.GetCurrentUICulture()));
		}
		bool result;
		lock (ApplicationInstanceCredentialCache)
		{
			result = ApplicationInstanceCredentialCache.Remove(target);
		}
		if (NativeMethods.CredDelete(target, NativeMethods.CredTypes.CRED_TYPE_GENERIC, 0))
		{
			result = true;
		}
		else
		{
			int lastWin32Error = Marshal.GetLastWin32Error();
			if (lastWin32Error != 1168)
			{
				throw new CredentialException(lastWin32Error);
			}
		}
		return result;
	}

	private bool PromptForCredentialsCredUi(IntPtr owner, bool storedCredentials)
	{
		NativeMethods.CREDUI_INFO pUiInfo = CreateCredUiInfo(owner, downlevelText: true);
		NativeMethods.CREDUI_FLAGS cREDUI_FLAGS = NativeMethods.CREDUI_FLAGS.DO_NOT_PERSIST | NativeMethods.CREDUI_FLAGS.ALWAYS_SHOW_UI | NativeMethods.CREDUI_FLAGS.GENERIC_CREDENTIALS;
		if (ShowSaveCheckBox)
		{
			cREDUI_FLAGS |= NativeMethods.CREDUI_FLAGS.SHOW_SAVE_CHECK_BOX;
		}
		StringBuilder stringBuilder = new StringBuilder(513);
		IntPtr zero = IntPtr.Zero;
		NativeMethods.CredUIReturnCodes credUIReturnCodes = NativeMethods.CredUIPromptForCredentials(ref pUiInfo, Target, IntPtr.Zero, 0, stringBuilder, 513u, zero, 256u, ref _isSaveChecked, cREDUI_FLAGS);
		switch (credUIReturnCodes)
		{
		case NativeMethods.CredUIReturnCodes.NO_ERROR:
		{
			StringBuilder stringBuilder2 = new StringBuilder(513);
			StringBuilder stringBuilder3 = new StringBuilder(337);
			if (NativeMethods.CredUIParseUserName(stringBuilder.ToString(), stringBuilder2, 513, stringBuilder3, 337) == NativeMethods.CredUIReturnCodes.NO_ERROR)
			{
				Credentials = new NetworkCredential(stringBuilder2.ToString(), CredentialUtils.MakeSecureStringFromPtr(zero), stringBuilder3.ToString());
				if (ShowSaveCheckBox)
				{
					_confirmTarget = Target;
					if (storedCredentials && !IsSaveChecked)
					{
						DeleteCredential(Target);
					}
				}
				return true;
			}
			return false;
		}
		case NativeMethods.CredUIReturnCodes.ERROR_CANCELLED:
			return false;
		default:
			throw new CredentialException((int)credUIReturnCodes);
		}
	}

	private bool PromptForCredentialsCredUiWin(IntPtr owner, bool storedCredentials)
	{
		NativeMethods.CREDUI_INFO pUiInfo = CreateCredUiInfo(owner, downlevelText: false);
		NativeMethods.CredUIWinFlags credUIWinFlags = NativeMethods.CredUIWinFlags.Generic;
		if (ShowSaveCheckBox)
		{
			credUIWinFlags |= NativeMethods.CredUIWinFlags.Checkbox;
		}
		IntPtr intPtr = IntPtr.Zero;
		IntPtr ppvOutAuthBuffer = IntPtr.Zero;
		IntPtr intPtr2 = ((SecurePassword == null) ? IntPtr.Zero : Marshal.SecureStringToCoTaskMemUnicode(SecurePassword));
		IntPtr intPtr3 = IntPtr.Zero;
		try
		{
			uint pcbPackedCredentials = 0u;
			if (!string.IsNullOrEmpty(Credentials.UserName))
			{
				NativeMethods.CredPackAuthenticationBuffer(0u, UserName, intPtr2, IntPtr.Zero, ref pcbPackedCredentials);
				if (pcbPackedCredentials != 0)
				{
					intPtr = Marshal.AllocCoTaskMem((int)pcbPackedCredentials);
					if (!NativeMethods.CredPackAuthenticationBuffer(0u, UserName, intPtr2, intPtr, ref pcbPackedCredentials))
					{
						throw new CredentialException(Marshal.GetLastWin32Error());
					}
				}
			}
			uint pulAuthPackage = 0u;
			uint pulOutAuthBufferSize;
			NativeMethods.CredUIReturnCodes credUIReturnCodes = NativeMethods.CredUIPromptForWindowsCredentials(ref pUiInfo, 0u, ref pulAuthPackage, intPtr, pcbPackedCredentials, out ppvOutAuthBuffer, out pulOutAuthBufferSize, ref _isSaveChecked, credUIWinFlags);
			switch (credUIReturnCodes)
			{
			case NativeMethods.CredUIReturnCodes.NO_ERROR:
			{
				StringBuilder stringBuilder = new StringBuilder(513);
				StringBuilder stringBuilder2 = new StringBuilder(337);
				int pcchMaxUserName = stringBuilder.Capacity;
				int pcchMaxPassword = 256;
				int pcchMaxDomainName = stringBuilder2.Capacity;
				intPtr3 = Marshal.AllocCoTaskMem(pcchMaxPassword);
				if (!NativeMethods.CredUnPackAuthenticationBuffer(0u, ppvOutAuthBuffer, pulOutAuthBufferSize, stringBuilder, ref pcchMaxUserName, stringBuilder2, ref pcchMaxDomainName, intPtr3, ref pcchMaxPassword))
				{
					throw new CredentialException(Marshal.GetLastWin32Error());
				}
				StringBuilder stringBuilder3 = new StringBuilder(513);
				StringBuilder stringBuilder4 = new StringBuilder(337);
				NativeMethods.CredUIReturnCodes credUIReturnCodes2 = NativeMethods.CredUIParseUserName(stringBuilder.ToString(), stringBuilder3, 513, stringBuilder4, 337);
				if (credUIReturnCodes2 == NativeMethods.CredUIReturnCodes.NO_ERROR)
				{
					Credentials = new NetworkCredential(stringBuilder3.ToString(), CredentialUtils.MakeSecureStringFromPtr(intPtr3, pcchMaxPassword), stringBuilder4.ToString());
					if (ShowSaveCheckBox)
					{
						_confirmTarget = Target;
						if (storedCredentials && !IsSaveChecked)
						{
							DeleteCredential(Target);
						}
					}
					return true;
				}
				if (NativeMethods.CredUIReturnCodes.ERROR_INVALID_ACCOUNT_NAME == credUIReturnCodes2)
				{
					return false;
				}
				throw new CredentialException((int)credUIReturnCodes2);
			}
			case NativeMethods.CredUIReturnCodes.ERROR_CANCELLED:
				return false;
			default:
				throw new CredentialException((int)credUIReturnCodes);
			}
		}
		finally
		{
			if (intPtr != IntPtr.Zero)
			{
				Marshal.FreeCoTaskMem(intPtr);
			}
			if (ppvOutAuthBuffer != IntPtr.Zero)
			{
				Marshal.FreeCoTaskMem(ppvOutAuthBuffer);
			}
			if (intPtr2 != IntPtr.Zero)
			{
				Marshal.FreeCoTaskMem(intPtr2);
			}
			if (intPtr3 != IntPtr.Zero)
			{
				Marshal.FreeCoTaskMem(intPtr3);
			}
		}
	}

	private NativeMethods.CREDUI_INFO CreateCredUiInfo(IntPtr owner, bool downlevelText)
	{
		NativeMethods.CREDUI_INFO cREDUI_INFO = new NativeMethods.CREDUI_INFO
		{
			hwndParent = owner,
			pszMessageText = _text,
			pszCaptionText = _caption
		};
		cREDUI_INFO.cbSize = (uint)Marshal.SizeOf((object)cREDUI_INFO);
		return cREDUI_INFO;
	}

	private bool RetrieveCredentials()
	{
		NetworkCredential networkCredential = RetrieveCredential(Target);
		if (networkCredential != null)
		{
			return true;
		}
		return false;
	}

	private static byte[] EncryptPassword(string password)
	{
		return ProtectedData.Protect(Encoding.UTF8.GetBytes(password), null, DataProtectionScope.CurrentUser);
	}

	private static string DecryptPassword(byte[] encrypted)
	{
		try
		{
			return Encoding.UTF8.GetString(ProtectedData.Unprotect(encrypted, null, DataProtectionScope.CurrentUser));
		}
		catch (CryptographicException)
		{
			return string.Empty;
		}
	}

	private bool RetrieveCredentialsFromApplicationInstanceCache()
	{
		if (UseApplicationInstanceCredentialCache)
		{
			NetworkCredential networkCredential = RetrieveCredentialFromApplicationInstanceCache(Target);
			if (networkCredential != null)
			{
				return true;
			}
		}
		return false;
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		components = new Container();
	}
}
