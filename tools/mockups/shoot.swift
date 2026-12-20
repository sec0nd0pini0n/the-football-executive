// Turns the pages of draw.py into pictures with macOS' own web view: swift shoot.swift <folder of pages> <folder for pictures>
import AppKit
import WebKit
let a = CommandLine.arguments, size = NSRect(x: 0, y: 0, width: 2090, height: 1313)
var pages = try! FileManager.default.contentsOfDirectory(atPath: a[1]).filter { $0.hasSuffix(".html") }.sorted()
final class Shooter: NSObject, WKNavigationDelegate {
    let view = WKWebView(frame: size)
    func next() {
        guard let p = pages.first else { exit(0) }
        view.navigationDelegate = self
        view.loadFileURL(URL(fileURLWithPath: a[1] + "/" + p), allowingReadAccessTo: URL(fileURLWithPath: a[1]))
    }
    func webView(_ v: WKWebView, didFinish n: WKNavigation!) {
        let s = WKSnapshotConfiguration(); s.rect = size; s.snapshotWidth = 1045
        v.takeSnapshot(with: s) { image, error in
            guard let t = image?.tiffRepresentation, let r = NSBitmapImageRep(data: t) else { print(error as Any); exit(1) }
            let p = pages.removeFirst()
            try! r.representation(using: .png, properties: [:])!.write(to: URL(fileURLWithPath: a[2] + "/" + p.replacingOccurrences(of: ".html", with: ".png")))
            print(p, r.pixelsWide, r.pixelsHigh); self.next()
        }
    }
}
let app = NSApplication.shared; app.setActivationPolicy(.prohibited)
let s = Shooter(); s.next(); app.run()
