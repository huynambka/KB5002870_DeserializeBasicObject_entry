#define DEBUG
using System;
using System.Collections;
using System.Collections.Specialized;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

internal sealed class FileSystemBrowser
{
	private static string DRIVE_COLUMN_NAME = "Drive";

	private static string DRIVE_FREE_SPACE_COLUMN_NAME = "FreeSpace";

	private static string DIR_COLUMN_NAME = "Dir";

	private static string DIR_ALLOWED_COLUMN_NAME = "Allowed";

	private static string FILE_COLUMN_NAME = "File";

	private static string FILE_EXISTS_COLUMN_NAME = "File Exists";

	private unsafe static string DIR_IS_ALLOWED = new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_01HIHLOKLC_00401_003F_0024AA_0040));

	private unsafe static string DIR_IS_NOT_ALLOWED = new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_01GBGANLPD_00400_003F_0024AA_0040));

	private unsafe static string FILE_EXISTS_TRUE = new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_01HIHLOKLC_00401_003F_0024AA_0040));

	private unsafe static string FILE_EXISTS_FALSE = new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_01GBGANLPD_00400_003F_0024AA_0040));

	private unsafe static string FILE_EXISTS_UNKNOWN = new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_02PGHGPEOM_0040_003F91_003F_0024AA_0040));

	private static FileAttributes RESTRICTED_DIR_ATTRIBUTES = FileAttributes.Hidden | FileAttributes.System | FileAttributes.Temporary;

	private static char[] DIR_SEPARATORS = new char[1];

	private static string[] ALLOWED_FILE_EXTENSIONS;

	private static string[] ALLOWED_FILE_FILTERS;

	private string allowedDirectoriesList;

	private unsafe StringCollection GetAllowedDirectoriesList()
	{
		string text = allowedDirectoriesList;
		StringCollection stringCollection = new StringCollection();
		if (text != null)
		{
			string[] array = text.Split(DIR_SEPARATORS);
			int num = 0;
			int num2 = array.Length;
			if (0 < num2)
			{
				do
				{
					string text2 = array[num].Trim();
					if (text2.Length > 0)
					{
						text2 = Path.GetFullPath(text2);
						if (text2.Length > 1 && text2[1] == ':')
						{
							if (!text2.EndsWith(new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_01KICIPPFI_0040_003F2_003F_0024AA_0040)), StringComparison.OrdinalIgnoreCase))
							{
								text2 += new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_01KICIPPFI_0040_003F2_003F_0024AA_0040));
							}
							if (!ContainsCaseInsensitive(stringCollection, text2))
							{
								stringCollection.Add(text2);
							}
						}
					}
					num++;
				}
				while (num < num2);
			}
		}
		return stringCollection;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	private bool ContainsCaseInsensitive(StringCollection items, string item)
	{
		byte condition = (byte)((null != items) ? 1 : 0);
		Debug.Assert(condition != 0);
		byte condition2 = (byte)((null != item) ? 1 : 0);
		Debug.Assert(condition2 != 0);
		int num = 0;
		int count = items.Count;
		if (0 < count)
		{
			do
			{
				if (0 != string.Compare(item, items[num], StringComparison.OrdinalIgnoreCase))
				{
					num++;
					continue;
				}
				return true;
			}
			while (num < count);
		}
		return false;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	private bool ContainsCaseSensitive(ref string[] items, int length, string item)
	{
		string[] array = items;
		byte condition = (byte)((array != null && (nint)array.LongLength >= length) ? 1 : 0);
		Debug.Assert(condition != 0);
		byte condition2 = ((length >= 0) ? ((byte)1) : ((byte)0));
		Debug.Assert(condition2 != 0);
		byte condition3 = (byte)((null != item) ? 1 : 0);
		Debug.Assert(condition3 != 0);
		int num = 0;
		if (0 < length)
		{
			do
			{
				if (0 != string.Compare(item, items[num], StringComparison.Ordinal))
				{
					num++;
					continue;
				}
				return true;
			}
			while (num < length);
		}
		return false;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	private bool CheckAttributes(DirectoryInfo dirInfo, string parentToStopAt)
	{
		byte condition = (byte)((dirInfo != null && parentToStopAt != null && dirInfo.FullName.Length > parentToStopAt.Length) ? 1 : 0);
		Debug.Assert(condition != 0);
		byte condition2 = ((0 == string.Compare(dirInfo.FullName, 0, parentToStopAt, 0, parentToStopAt.Length, StringComparison.OrdinalIgnoreCase)) ? ((byte)1) : ((byte)0));
		Debug.Assert(condition2 != 0);
		int num = 0;
		string fullName = dirInfo.FullName;
		int num2 = parentToStopAt.Length;
		int length = fullName.Length;
		if (num2 < length)
		{
			do
			{
				if (fullName[num2] == '\\')
				{
					num++;
				}
				num2++;
			}
			while (num2 < length);
		}
		byte condition3;
		while (true)
		{
			if ((dirInfo.Attributes & RESTRICTED_DIR_ATTRIBUTES) == 0)
			{
				dirInfo = dirInfo.Parent;
				num += -1;
				if (dirInfo != null)
				{
					if (num != 0)
					{
						continue;
					}
				}
				else if (num != 0)
				{
					condition3 = 0;
					break;
				}
				condition3 = 1;
				break;
			}
			return false;
		}
		Debug.Assert(condition3 != 0);
		return num == 0;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	private unsafe bool VerifyAndCanonicalizeInputDir(ref string path)
	{
		string text = path;
		if (text != null && Path.IsPathRooted(path = text.Trim()) && path.Length > 1 && path[1] == ':' && !path.EndsWith(new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_01JLIPDDHJ_0040_003F3_003F_0024AA_0040)), StringComparison.OrdinalIgnoreCase) && Directory.Exists(path = Path.GetFullPath(path)))
		{
			if (!path.EndsWith(new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_01KICIPPFI_0040_003F2_003F_0024AA_0040)), StringComparison.OrdinalIgnoreCase))
			{
				path += new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_01KICIPPFI_0040_003F2_003F_0024AA_0040));
			}
			return true;
		}
		return false;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	private unsafe bool IsPathAllowed(string path)
	{
		StringCollection stringCollection = GetAllowedDirectoriesList();
		int length = path.Length;
		string text = null;
		int num = 0;
		int count = stringCollection.Count;
		if (0 >= count)
		{
			goto IL_0089;
		}
		while (true)
		{
			string text2 = stringCollection[num];
			int length2 = text2.Length;
			Debug.Assert(text2.EndsWith(new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_01KICIPPFI_0040_003F2_003F_0024AA_0040)), StringComparison.OrdinalIgnoreCase), new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0FL_0040BAGPINHB_0040The_003F5_003F8GetAllowedDirectories_003F8_003F5meth_0040)));
			if (length <= length2)
			{
				if (0 == string.Compare(path, text2, StringComparison.OrdinalIgnoreCase))
				{
					break;
				}
			}
			else if (0 == string.Compare(path, 0, text2, 0, length2, StringComparison.OrdinalIgnoreCase) && (text == null || text.Length < length2))
			{
				text = text2;
			}
			num++;
			if (num < count)
			{
				continue;
			}
			goto IL_0089;
		}
		goto IL_00a0;
		IL_00a3:
		int num2;
		return (byte)num2 != 0;
		IL_0089:
		if (text != null && CheckAttributes(new DirectoryInfo(path), text))
		{
			goto IL_00a0;
		}
		num2 = 0;
		goto IL_00a3;
		IL_00a0:
		num2 = 1;
		goto IL_00a3;
	}

	public void SetAllowedDirectories(string value)
	{
		allowedDirectoriesList = value;
	}

	public unsafe DataTable GetLogicalDrives()
	{
		//IL_012d: Expected I, but got I8
		//IL_012d: Expected I, but got I8
		string[] array = null;
		StringCollection stringCollection = GetAllowedDirectoriesList();
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		DataColumnCollection columns = dataTable.Columns;
		DataRowCollection rows = dataTable.Rows;
		array = new string[stringCollection.Count];
		int num = 0;
		columns.Add(DRIVE_COLUMN_NAME, typeof(string));
		columns.Add(DRIVE_FREE_SPACE_COLUMN_NAME, typeof(ulong));
		int num2 = 0;
		int count = stringCollection.Count;
		if (0 < count)
		{
			do
			{
				string pathRoot = Path.GetPathRoot(stringCollection[num2]);
				byte condition = (byte)((pathRoot != null && pathRoot.Length == 3 && pathRoot[1] == ':' && pathRoot[2] == '\\') ? 1 : 0);
				Debug.Assert(condition != 0, new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0FB_0040PPFCPBME_0040The_003F5_003F8GetAllowedDirectories_003F8_003F5meth_0040)));
				pathRoot = pathRoot.ToUpper(CultureInfo.InvariantCulture);
				if (!ContainsCaseSensitive(ref array, num, pathRoot))
				{
					array[num] = pathRoot;
					num++;
				}
				num2++;
			}
			while (num2 < count);
		}
		Array.Sort((Array)array, 0, num);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out _ULARGE_INTEGER uLARGE_INTEGER);
		for (int i = 0; i < num; i++)
		{
			string text = array[i];
			if (!Directory.Exists(text))
			{
				continue;
			}
			IntPtr ptr = Marshal.StringToHGlobalUni(text);
			try
			{
				if (global::_003CModule_003E.GetDiskFreeSpaceExW((ushort*)ptr.ToPointer(), &uLARGE_INTEGER, null, null) != 0)
				{
					rows.Add(text.Substring(0, 2), ((ulong)(*(long*)(&uLARGE_INTEGER)) >> 20).ToString(NumberFormatInfo.InvariantInfo));
				}
				else
				{
					Debug.Assert(condition: false, new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0CJ_0040DIPMFGPN_0040The_003F5GetDiskFreeSpaceEx_003F5function_003F5_0040)));
				}
			}
			finally
			{
				Marshal.FreeCoTaskMem(ptr);
			}
		}
		return dataTable;
	}

	public DataTable GetAllowedDirectories()
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		DataColumnCollection columns = dataTable.Columns;
		DataRowCollection rows = dataTable.Rows;
		StringCollection stringCollection = GetAllowedDirectoriesList();
		columns.Add(DIR_COLUMN_NAME, typeof(string));
		int num = 0;
		int count = stringCollection.Count;
		if (0 < count)
		{
			do
			{
				string text = stringCollection[num];
				if (Directory.Exists(text))
				{
					rows.Add(text);
				}
				num++;
			}
			while (num < count);
		}
		return dataTable;
	}

	public unsafe DataTable GetDirectories(string path)
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		DataColumnCollection columns = dataTable.Columns;
		columns.Add(DIR_COLUMN_NAME, typeof(string));
		columns.Add(DIR_ALLOWED_COLUMN_NAME, typeof(int));
		DirectoryInfo directoryInfo;
		StringCollection stringCollection2;
		Hashtable hashtable;
		if (VerifyAndCanonicalizeInputDir(ref path))
		{
			directoryInfo = new DirectoryInfo(path);
			StringCollection stringCollection = GetAllowedDirectoriesList();
			int length = path.Length;
			bool flag = false;
			stringCollection2 = new StringCollection();
			string text = null;
			hashtable = new Hashtable();
			int num = 0;
			int count = stringCollection.Count;
			if (0 < count)
			{
				do
				{
					string text2 = stringCollection[num];
					int length2 = text2.Length;
					if (Directory.Exists(text2))
					{
						Debug.Assert(text2.EndsWith(new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_01KICIPPFI_0040_003F2_003F_0024AA_0040)), StringComparison.OrdinalIgnoreCase), new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0FL_0040BAGPINHB_0040The_003F5_003F8GetAllowedDirectories_003F8_003F5meth_0040)));
						if (length <= length2)
						{
							if (0 == string.Compare(path, 0, text2, 0, length, StringComparison.OrdinalIgnoreCase))
							{
								if (length2 == length)
								{
									flag = true;
								}
								else
								{
									int num2 = text2.IndexOf(new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_01KICIPPFI_0040_003F2_003F_0024AA_0040)), length, StringComparison.OrdinalIgnoreCase);
									byte condition = ((num2 > length) ? ((byte)1) : ((byte)0));
									Debug.Assert(condition != 0, new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_05EOEPIGAH_0040BUG_003F5_003F_0024CB_003F_0024AA_0040)));
									string text3 = text2.Substring(length, num2 - length);
									byte condition2 = ((text3.Length > 0) ? ((byte)1) : ((byte)0));
									Debug.Assert(condition2 != 0, new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0FA_0040IHPOCPAC_0040The_003F5_003F8GetAllowedDirectories_003F8_003F5meth_0040)));
									if (!ContainsCaseInsensitive(stringCollection2, text3))
									{
										stringCollection2.Add(text3);
									}
									if (num2 + 1 == length2)
									{
										hashtable[text3] = null;
									}
								}
							}
						}
						else if (0 == string.Compare(path, 0, text2, 0, length2, StringComparison.OrdinalIgnoreCase) && (text == null || text.Length < length2))
						{
							text = text2;
						}
					}
					num++;
				}
				while (num < count);
				if (flag)
				{
					goto IL_0256;
				}
			}
			if (text != null && CheckAttributes(directoryInfo, text))
			{
				goto IL_0256;
			}
			if (stringCollection2.Count > 0)
			{
				DataRowCollection rows = dataTable.Rows;
				string[] array = new string[stringCollection2.Count];
				stringCollection2.CopyTo(array, 0);
				Array.Sort(array, StringComparer.OrdinalIgnoreCase);
				int num3 = 0;
				int num4 = array.Length;
				if (0 < num4)
				{
					do
					{
						string text4 = array[num3];
						string key = text4;
						object[] array2 = new object[2] { text4, null };
						string text5 = ((!hashtable.Contains(key)) ? DIR_IS_NOT_ALLOWED : DIR_IS_ALLOWED);
						array2[1] = text5;
						rows.Add(array2);
						num3++;
					}
					while (num3 < num4);
				}
			}
			goto IL_02cd;
		}
		goto IL_02da;
		IL_02cd:
		stringCollection2.Clear();
		hashtable.Clear();
		goto IL_02da;
		IL_0256:
		DataRowCollection rows2 = dataTable.Rows;
		DirectoryInfo[] directories = directoryInfo.GetDirectories();
		int num5 = 0;
		int num6 = directories.Length;
		if (0 < num6)
		{
			do
			{
				DirectoryInfo directoryInfo2 = directories[num5];
				if ((directoryInfo2.Attributes & RESTRICTED_DIR_ATTRIBUTES) == 0 || ContainsCaseInsensitive(stringCollection2, directoryInfo2.Name))
				{
					rows2.Add(directoryInfo2.Name, DIR_IS_ALLOWED);
				}
				num5++;
			}
			while (num5 < num6);
		}
		goto IL_02cd;
		IL_02da:
		return dataTable;
	}

	public unsafe DataTable GetFiles(string path)
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add(FILE_COLUMN_NAME, typeof(string));
		DataRowCollection rows;
		byte condition;
		if (VerifyAndCanonicalizeInputDir(ref path) && IsPathAllowed(path))
		{
			rows = dataTable.Rows;
			if (ALLOWED_FILE_FILTERS != null && ALLOWED_FILE_EXTENSIONS != null)
			{
				int num = ALLOWED_FILE_EXTENSIONS.Length;
				if ((nint)ALLOWED_FILE_FILTERS.LongLength == num)
				{
					condition = 1;
					goto IL_0075;
				}
			}
			condition = 0;
			goto IL_0075;
		}
		goto IL_0100;
		IL_0100:
		return dataTable;
		IL_0075:
		Debug.Assert(condition != 0, new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0M_0040IEFJOKLM_0040FATAL_003F5BUG_003F5_003F_0024CB_003F_0024AA_0040)));
		int num2 = 0;
		int num3 = ALLOWED_FILE_FILTERS.Length;
		if (0 < num3)
		{
			do
			{
				string[] files = Directory.GetFiles(path, ALLOWED_FILE_FILTERS[num2]);
				int length = ALLOWED_FILE_EXTENSIONS[num2].Length;
				int num4 = 0;
				int num5 = files.Length;
				if (0 < num5)
				{
					do
					{
						string path2 = files[num4];
						if (Path.GetExtension(path2).Length == length)
						{
							rows.Add(Path.GetFileName(path2));
						}
						num4++;
					}
					while (num4 < num5);
				}
				num2++;
			}
			while (num2 < num3);
		}
		goto IL_0100;
	}

	public DataTable FileExists(string filename)
	{
		string text = null;
		string extension = Path.GetExtension(filename);
		string text2 = FILE_EXISTS_UNKNOWN;
		if (extension != null)
		{
			int num = 0;
			int num2 = ALLOWED_FILE_EXTENSIONS.Length;
			if (0 < num2)
			{
				do
				{
					if (0 != string.Compare(extension, ALLOWED_FILE_EXTENSIONS[num], StringComparison.OrdinalIgnoreCase))
					{
						num++;
						continue;
					}
					int num3 = filename.LastIndexOf('\\');
					if (num3 != -1)
					{
						text = filename.Substring(0, num3 + 1);
						if (VerifyAndCanonicalizeInputDir(ref text) && IsPathAllowed(text))
						{
							text2 = ((!File.Exists(filename)) ? FILE_EXISTS_FALSE : FILE_EXISTS_TRUE);
						}
					}
					break;
				}
				while (num < num2);
			}
		}
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		DataColumnCollection columns = dataTable.Columns;
		object[] array = new object[1];
		columns.Add(FILE_EXISTS_COLUMN_NAME, typeof(int));
		array[0] = text2;
		dataTable.Rows.Add(array);
		return dataTable;
	}

	unsafe static FileSystemBrowser()
	{
		DIR_SEPARATORS[0] = '|';
		ALLOWED_FILE_EXTENSIONS = new string[3];
		ALLOWED_FILE_EXTENSIONS[0] = new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_04LMECNKIO_0040_003F4abf_003F_0024AA_0040));
		ALLOWED_FILE_EXTENSIONS[1] = new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_04FPOLKAEB_0040_003F4log_003F_0024AA_0040));
		ALLOWED_FILE_EXTENSIONS[2] = new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_05HKJIPMFI_0040_003F4xlsx_003F_0024AA_0040));
		ALLOWED_FILE_FILTERS = new string[3];
		ALLOWED_FILE_FILTERS[0] = new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_05GNJFKKGA_0040_003F_0024CK_003F4abf_003F_0024AA_0040));
		ALLOWED_FILE_FILTERS[1] = new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_05IODMNAKP_0040_003F_0024CK_003F4log_003F_0024AA_0040));
		ALLOWED_FILE_FILTERS[2] = new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_06DNPLOEFH_0040_003F_0024CK_003F4xlsx_003F_0024AA_0040));
	}
}
