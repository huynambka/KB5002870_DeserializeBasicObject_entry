using System;

namespace Microsoft.Office.Server.Powerpoint.Core.Interface;

[CLSCompliant(false)]
[Serializable]
public sealed class InGetNativeFormatDataParams
{
	private uint[] m_shapeIds;

	private EditSlideId[] m_slideIds;

	private EditSlideId m_slideId;

	public uint[] ShapeIds
	{
		get
		{
			return m_shapeIds;
		}
		set
		{
			m_shapeIds = value;
		}
	}

	public EditSlideId[] SlideIds
	{
		get
		{
			return m_slideIds;
		}
		set
		{
			m_slideIds = value;
		}
	}

	public EditSlideId SlideId
	{
		get
		{
			return m_slideId;
		}
		set
		{
			m_slideId = value;
		}
	}
}
