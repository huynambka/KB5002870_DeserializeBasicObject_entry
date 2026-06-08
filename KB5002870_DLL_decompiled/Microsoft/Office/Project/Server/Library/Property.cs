using System.Globalization;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Project.Server.Library;

public class Property
{
	private const int MaxSmallColumnSize = 255;

	private const int SqlSmallColumnMax = 90;

	private Classification classification;

	private string databaseColumnName;

	private string databasePropertyIdentifier;

	private bool isFixedLength;

	private bool mayDefer;

	private string parameterName;

	private PropertyType propertyType;

	private int size;

	private string tableName;

	private VarEnum varEnum;

	private int winprojPid;

	public Classification Classification => classification;

	public string DatabaseColumnName => databaseColumnName;

	public string DatabaseColumnType
	{
		get
		{
			switch (VarEnum)
			{
			case VarEnum.VT_BOOL:
				return "bit";
			case VarEnum.VT_DATE:
				return "datetime";
			case VarEnum.VT_I2:
			case VarEnum.VT_UI2:
				return "smallint";
			case VarEnum.VT_I4:
			case VarEnum.VT_UI4:
				return "int";
			case VarEnum.VT_R4:
				return "real";
			case VarEnum.VT_R8:
				return "decimal(25,6)";
			case VarEnum.VT_I8:
				return "decimal";
			case VarEnum.VT_CLSID:
				return "uniqueidentifier";
			case VarEnum.VT_STREAMED_OBJECT:
			case VarEnum.VT_STORED_OBJECT:
				return "image";
			case VarEnum.VT_CY:
			case VarEnum.VT_BSTR:
			{
				int num = size;
				if (VarEnum == VarEnum.VT_BSTR)
				{
					num /= 2;
				}
				if (num == 0)
				{
					num = 255;
				}
				if (num >= 90)
				{
					switch (winprojPid)
					{
					default:
						return "ntext";
					case 188743694:
					case 188743782:
					case 205520897:
					case 205520898:
					case 222298113:
					case 255852692:
					case 255852693:
					case 255852831:
						break;
					}
				}
				num--;
				if (num <= 255)
				{
					return "nvarchar  ( " + num.ToString(CultureInfo.InvariantCulture) + " )";
				}
				return "ntext";
			}
			case VarEnum.VT_USERDEFINED:
			{
				int num2 = ((!isFixedLength || size == 0) ? 255 : size);
				if (num2 <= 255)
				{
					return "varbinary  ( " + num2.ToString(CultureInfo.InvariantCulture) + " )";
				}
				return "image";
			}
			default:
				if (mayDefer)
				{
					return "image";
				}
				if (size < 255)
				{
					return "nvarchar  ( " + ((size == 0) ? 255 : size).ToString(CultureInfo.InvariantCulture) + " )";
				}
				return "ntext";
			}
		}
	}

	public string DatabasePropertyIdentifier => databasePropertyIdentifier;

	public VarEnum VarEnum => varEnum;

	public bool Intrinsic => true;

	public string ParameterName => parameterName;

	public int Size => size;

	public string TableName => tableName;

	public PropertyType Type => propertyType;

	public int WinprojPid => winprojPid;

	protected internal Property(PropertyType propertyType, int winprojPid, string databasePropertyIdentifier, string databaseColumnName, int size, VarEnum varEnum, string tableName, Classification classification, bool isFixedLength, bool mayDefer)
	{
		this.propertyType = propertyType;
		this.winprojPid = winprojPid;
		this.databasePropertyIdentifier = databasePropertyIdentifier;
		this.size = size;
		this.tableName = tableName;
		this.databaseColumnName = databaseColumnName;
		parameterName = ((databaseColumnName == null) ? null : ("@" + databaseColumnName));
		this.classification = classification;
		this.varEnum = varEnum;
		this.isFixedLength = isFixedLength;
		this.mayDefer = mayDefer;
	}

	protected internal Property(PropertyType propertyType, int winprojPid, string databaseColumnName)
	{
		this.propertyType = propertyType;
		this.winprojPid = winprojPid;
		this.databaseColumnName = databaseColumnName;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "Property({0},{1:X},{2},{3})", winprojPid, winprojPid, tableName, databaseColumnName);
	}
}
