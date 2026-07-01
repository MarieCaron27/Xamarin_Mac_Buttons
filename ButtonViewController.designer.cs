// WARNING
//
// This file has been generated automatically by Rider IDE
//   to store outlets and actions made in Xcode.
// If it is removed, they will be lost.
// Manual changes to this file may not be handled correctly.
//
using Foundation;
using System.CodeDom.Compiler;

namespace boutons
{
	[Register ("ButtonViewController")]
	partial class ButtonViewController
	{
		[Outlet]
		AppKit.NSButtonCell BtnOutlet { get; set; }

		[Outlet]
		AppKit.NSTextField FeedBackLabel { get; set; }

		[Outlet]
		AppKit.NSView LoremIpsum { get; set; }

		[Outlet]
		AppKit.NSTextField LoremIpsum2 { get; set; }

		[Action ("BtnAction:")]
		partial void BtnAction (AppKit.NSButton sender);

		[Action ("BtnDisclosure:")]
		partial void BtnDisclosure (AppKit.NSButton sender);

		[Action ("BtnGradient:")]
		partial void BtnGradient (AppKit.NSButton sender);

		[Action ("BtnHelp:")]
		partial void BtnHelp (AppKit.NSButton sender);

		[Action ("BtnImageView:")]
		partial void BtnImageView (AppKit.NSButton sender);

		[Action ("BtnPush:")]
		partial void BtnPush (AppKit.NSButton sender);

		[Action ("BtnRecessed:")]
		partial void BtnRecessed (AppKit.NSButton sender);

		[Action ("BtnRoundedTextured:")]
		partial void BtnRoundedTextured (AppKit.NSButton sender);

		[Action ("BtnRoundRect:")]
		partial void BtnRoundRect (AppKit.NSButton sender);

		[Action ("BtnTextured:")]
		partial void BtnTextured (AppKit.NSButton sender);

		void ReleaseDesignerOutlets ()
		{
			if (FeedBackLabel != null) {
				FeedBackLabel.Dispose ();
				FeedBackLabel = null;
			}

			if (LoremIpsum != null) {
				LoremIpsum.Dispose ();
				LoremIpsum = null;
			}

			if (LoremIpsum2 != null) {
				LoremIpsum2.Dispose ();
				LoremIpsum2 = null;
			}

			if (BtnOutlet != null) {
				BtnOutlet.Dispose ();
				BtnOutlet = null;
			}

		}
	}
}
