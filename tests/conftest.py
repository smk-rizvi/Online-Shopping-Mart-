"""
Pytest configuration and fixtures for Selenium tests.
Provides browser setup, teardown, and utility functions.
"""
import pytest
import os
from selenium import webdriver
from selenium.webdriver.chrome.service import Service
from selenium.webdriver.chrome.options import Options
from webdriver_manager.chrome import ChromeDriverManager
from dotenv import load_dotenv

# Load environment variables from .env file
load_dotenv()

# Configuration
BASE_URL = os.getenv("BASE_URL", "http://localhost:5173")
API_BASE_URL = os.getenv("API_BASE_URL", "http://localhost:5000")
HEADLESS = os.getenv("HEADLESS", "true").lower() == "true"


@pytest.fixture(scope="function")
def chrome_driver():
    """
    Provides a Chrome WebDriver instance for tests.
    Configures headless mode for CI/CD environments.
    """
    chrome_options = Options()
    
    # Enable headless mode for CI/CD (Jenkins)
    if HEADLESS:
        chrome_options.add_argument("--headless=new")
    
    # Additional options for stability
    chrome_options.add_argument("--no-sandbox")
    chrome_options.add_argument("--disable-dev-shm-usage")
    chrome_options.add_argument("--disable-gpu")
    chrome_options.add_argument("--window-size=1920,1080")
    chrome_options.add_argument("--disable-blink-features=AutomationControlled")
    chrome_options.add_experimental_option("excludeSwitches", ["enable-automation"])
    chrome_options.add_experimental_option('useAutomationExtension', False)
    
    # Initialize driver - try to get service from ChromeDriver manager, fallback to system Chrome
    try:
        service = Service(ChromeDriverManager().install())
        driver = webdriver.Chrome(service=service, options=chrome_options)
    except Exception:
        # Fallback: use Chrome directly without service
        driver = webdriver.Chrome(options=chrome_options)
    
    # Implicit wait
    driver.implicitly_wait(10)
    
    yield driver
    
    # Cleanup
    driver.quit()


@pytest.fixture(scope="session")
def base_url():
    """Provides the base URL for the application."""
    return BASE_URL


@pytest.fixture(scope="session")
def api_base_url():
    """Provides the API base URL."""
    return API_BASE_URL


def pytest_configure(config):
    """Configure pytest with custom markers."""
    config.addinivalue_line("markers", "auth: mark test as authentication test")
    config.addinivalue_line("markers", "products: mark test as product test")
    config.addinivalue_line("markers", "cart: mark test as cart test")
    config.addinivalue_line("markers", "checkout: mark test as checkout test")
    config.addinivalue_line("markers", "admin: mark test as admin test")
    config.addinivalue_line("markers", "smoke: mark test as smoke test")
