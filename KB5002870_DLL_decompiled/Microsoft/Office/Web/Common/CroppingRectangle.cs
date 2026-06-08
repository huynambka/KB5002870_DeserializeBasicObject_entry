using System.Runtime.Serialization;

namespace Microsoft.Office.Web.Common;

[DataContract]
public class CroppingRectangle
{
	[DataMember]
	public int Bottom { get; private set; }

	[DataMember]
	public int Left { get; private set; }

	[DataMember]
	public int Right { get; private set; }

	[DataMember]
	public int Top { get; private set; }

	[DataMember]
	public bool IsInsetCrop { get; private set; }

	public CroppingRectangle(int bottom, int left, int right, int top)
	{
		Bottom = bottom;
		Left = left;
		Right = right;
		Top = top;
		IsInsetCrop = checked(bottom >= 0 && left >= 0 && right >= 0 && top >= 0 && left + right <= 100000 && top + bottom <= 100000);
	}
}
