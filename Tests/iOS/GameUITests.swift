import XCTest

final class GameUITests: XCTestCase {
    private var app: XCUIApplication!
    private func launchGame() {
        continueAfterFailure = false
        XCUIDevice.shared.orientation = .landscapeLeft
        app = XCUIApplication(bundleIdentifier: "com.ellery.Porchlight")
        app.launchArguments = ["-AppleLanguages", "(en)", "-AppleLocale", "en_US"]
        app.launch()
        XCTAssertTrue(app.wait(for: .runningForeground, timeout: 25))
        sleep(5)
        XCTAssertGreaterThan(app.frame.width, app.frame.height)
        print("Unity window", app.frame)
    }
    private func p(_ x: CGFloat, _ y: CGFloat) -> XCUICoordinate {
        app.coordinate(withNormalizedOffset: CGVector(dx: x, dy: y))
    }
    private func take(_ name: String) {
        usleep(490000)
        let image = XCTAttachment(screenshot: XCUIScreen.main.screenshot())
        image.name = name
        image.lifetime = .keepAlways
        add(image)
    }
    func testStory() {
        launchGame()
        take("01-home")
        p(0.184,0.55).tap()
        take("02-prologue")
        for _ in 1...3 { p(0.65,0.8).tap(); usleep(350000) }
        take("03-road")
        p(0.17,0.76).press(forDuration: 0.11, thenDragTo: p(0.16,0.59), withVelocity: .fast, thenHoldForDuration: 1.92)
        take("04-spring")
        p(0.62,0.8).tap()
        take("05-next")
        p(app.frame.width / app.frame.height > 1.9 ? 0.9 : 0.94, 0.073).tap()
        take("06-pause")
        p(0.5,0.81).tap()
        take("07-return")
        app.terminate()
        launchGame()
        p(0.184,0.55).tap()
        take("08-resumed")
        XCTAssertEqual(app.state,.runningForeground)
    }
    func testMirrors() {
        launchGame()
        let pad = app.frame.width / app.frame.height < 1.8
        p(pad ? 0.832 : 0.826,0.068).tap()
        take("21-other-language")
        p(0.164,0.797).tap()
        take("22-playground")
        p(0.438,0.54).tap()
        sleep(1)
        take("23-first-cabinet")
        p(0.18,0.865).tap()
        take("24-hint")
        let width = 720 * app.frame.width / app.frame.height
        let face = min(679,width*0.549)
        let unit = min(121,face/5.7)
        let left = max(width/2 - face*0.89,pad ? 37 : 134)
        p((left+face/2+1.63*unit)/width,(349-unit)/720).tap()
        take("25-rotated")
        p(0.416,0.864).tap()
        sleep(4)
        take("26-next-cabinet")
        XCTAssertEqual(app.state,.runningForeground)
    }
    func testPractice() {
        launchGame()
        take("11-phone-home")
        p(0.17,0.678).tap()
        take("12-hug-fight")
        let pad = app.frame.width / app.frame.height < 1.8
        p(pad ? 0.9 : 0.873,0.872).press(forDuration: 1.51)
        take("13-strike")
        p(pad ? 0.75 : 0.779,0.85).tap()
        take("14-dash")
        p(pad ? 0.804 : 0.817,0.66).tap()
        take("15-anchor")
        XCTAssertEqual(app.state,.runningForeground)
    }
}
