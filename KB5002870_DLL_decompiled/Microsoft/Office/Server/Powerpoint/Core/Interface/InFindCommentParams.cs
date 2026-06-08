namespace Microsoft.Office.Server.Powerpoint.Core.Interface;

public sealed class InFindCommentParams
{
	private EditSlideId m_startSlideId;

	private int m_requestType;

	public int RequestType
	{
		get
		{
			return m_requestType;
		}
		set
		{
			m_requestType = value;
		}
	}

	public EditSlideId StartSlideId
	{
		get
		{
			return m_startSlideId;
		}
		set
		{
			m_startSlideId = value;
		}
	}
}
