namespace Microsoft.Office.Project.PWA;

public class PJLanguageDirection
{
	private const string Direction_Left = "Left";

	private const string Direction_left = "left";

	private const string Direction_Right = "Right";

	private const string Direction_right = "right";

	private const string Dir_Ltr = "ltr";

	internal const string Dir_Rtl = "rtl";

	public string Left { get; private set; }

	public string Right { get; private set; }

	public string left { get; private set; }

	public string right { get; private set; }

	public string Dir { get; private set; }

	public PJLanguageDirection(bool isRightToLeft)
	{
		if (isRightToLeft)
		{
			Left = "Right";
			left = "right";
			Right = "Left";
			right = "left";
			Dir = "rtl";
		}
		else
		{
			Left = "Left";
			left = "left";
			Right = "Right";
			right = "right";
			Dir = "ltr";
		}
	}
}
