using System.Drawing;
using System.Windows.Forms;

namespace Microsoft.Data.ConnectionUI;

public class ContextHelpEventArgs : HelpEventArgs
{
	private DataConnectionDialogContext _context;

	public DataConnectionDialogContext Context => _context;

	public ContextHelpEventArgs(DataConnectionDialogContext context, Point mousePos)
		: base(mousePos)
	{
		_context = context;
	}
}
