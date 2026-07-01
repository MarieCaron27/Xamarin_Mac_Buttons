// WARNING
// This file has been generated automatically by Rider IDE to
// mirror C# types. Changes in this file made by drag-connecting
// from the UI designer will be synchronized back to C#, but
// more complex manual changes may not transfer correctly.


#import <Foundation/Foundation.h>
#import <AppKit/AppKit.h>


@interface ButtonViewController : NSViewController {
	NSButtonCell *_BtnOutlet;
	NSTextField *_FeedBackLabel;
	NSView *_LoremIpsum;
	NSTextField *_LoremIpsum2;
}

@property (nonatomic, retain) IBOutlet NSButtonCell *BtnOutlet;

@property (nonatomic, retain) IBOutlet NSTextField *FeedBackLabel;

@property (nonatomic, retain) IBOutlet NSView *LoremIpsum;

@property (nonatomic, retain) IBOutlet NSTextField *LoremIpsum2;

- (IBAction)BtnAction:(NSButton *)sender;

- (IBAction)BtnDisclosure:(NSButton *)sender;

- (IBAction)BtnGradient:(NSButton *)sender;

- (IBAction)BtnHelp:(NSButton *)sender;

- (IBAction)BtnImageView:(NSButton *)sender;

- (IBAction)BtnPush:(NSButton *)sender;

- (IBAction)BtnRecessed:(NSButton *)sender;

- (IBAction)BtnRoundedTextured:(NSButton *)sender;

- (IBAction)BtnRoundRect:(NSButton *)sender;

- (IBAction)BtnTextured:(NSButton *)sender;

@end
