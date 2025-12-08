"""
Utility functions and helper methods for Selenium tests.
"""
from selenium.webdriver.common.by import By
from selenium.webdriver.support.ui import WebDriverWait
from selenium.webdriver.support import expected_conditions as EC
from selenium.webdriver.common.keys import Keys
from selenium.webdriver.common.action_chains import ActionChains
import time


class WebDriverWaitHelper:
    """Helper class for common WebDriver waits and actions."""
    
    DEFAULT_TIMEOUT = 10
    
    @staticmethod
    def wait_for_element(driver, locator, timeout=DEFAULT_TIMEOUT):
        """Wait for an element to be present and visible."""
        return WebDriverWait(driver, timeout).until(
            EC.presence_of_element_located(locator)
        )
    
    @staticmethod
    def wait_for_clickable(driver, locator, timeout=DEFAULT_TIMEOUT):
        """Wait for an element to be clickable."""
        return WebDriverWait(driver, timeout).until(
            EC.element_to_be_clickable(locator)
        )
    
    @staticmethod
    def wait_for_text(driver, locator, text, timeout=DEFAULT_TIMEOUT):
        """Wait for an element to contain specific text."""
        return WebDriverWait(driver, timeout).until(
            EC.text_to_be_present_in_element(locator, text)
        )
    
    @staticmethod
    def wait_for_url(driver, url, timeout=DEFAULT_TIMEOUT):
        """Wait for the URL to match."""
        return WebDriverWait(driver, timeout).until(
            EC.url_contains(url)
        )
    
    @staticmethod
    def wait_for_invisibility(driver, locator, timeout=DEFAULT_TIMEOUT):
        """Wait for an element to become invisible."""
        return WebDriverWait(driver, timeout).until(
            EC.invisibility_of_element_located(locator)
        )


class PageObjectBase:
    """Base class for Page Object Model."""
    
    def __init__(self, driver, base_url):
        self.driver = driver
        self.base_url = base_url
        self.wait_helper = WebDriverWaitHelper()
    
    def navigate_to(self, path=""):
        """Navigate to a page."""
        url = self.base_url + path
        self.driver.get(url)
        time.sleep(1)  # Allow page to load
    
    def find_element(self, locator):
        """Find element with implicit wait."""
        return self.wait_helper.wait_for_element(self.driver, locator)
    
    def find_elements(self, locator):
        """Find multiple elements."""
        return self.driver.find_elements(*locator)
    
    def click_element(self, locator):
        """Click element after waiting for it to be clickable."""
        element = self.wait_helper.wait_for_clickable(self.driver, locator)
        element.click()
    
    def type_text(self, locator, text):
        """Type text into an element."""
        element = self.find_element(locator)
        element.clear()
        element.send_keys(text)
    
    def get_text(self, locator):
        """Get text from an element."""
        element = self.find_element(locator)
        return element.text
    
    def is_element_visible(self, locator):
        """Check if element is visible."""
        try:
            self.wait_helper.wait_for_element(self.driver, locator, timeout=5)
            return True
        except:
            return False
    
    def wait_and_switch_to_alert(self):
        """Wait for alert and switch to it."""
        WebDriverWait(self.driver, 10).until(EC.alert_is_present())
        return self.driver.switch_to.alert
    
    def scroll_to_element(self, locator):
        """Scroll to element."""
        element = self.find_element(locator)
        ActionChains(self.driver).move_to_element(element).perform()
    
    def get_current_url(self):
        """Get current URL."""
        return self.driver.current_url
    
    def refresh_page(self):
        """Refresh current page."""
        self.driver.refresh()
        time.sleep(1)


class TestDataGenerator:
    """Generate test data for test cases."""
    
    @staticmethod
    def generate_email(prefix="testuser"):
        """Generate unique email."""
        import uuid
        return f"{prefix}_{str(uuid.uuid4())[:8]}@test.com"
    
    @staticmethod
    def generate_product_name():
        """Generate unique product name."""
        import uuid
        return f"TestProduct_{str(uuid.uuid4())[:8]}"


def log_test_step(message):
    """Log a test step for debugging."""
    print(f"\n[TEST STEP] {message}")


def take_screenshot(driver, filename):
    """Take screenshot for debugging."""
    driver.save_screenshot(f"screenshots/{filename}.png")
