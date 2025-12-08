# Selenium Test Suite - Shopping Mart Application

## 📋 Overview

This directory contains the Selenium-based automated test suite for the **Secure Online Shopping Mart** application. The tests are designed to run in a containerized Docker environment and are integrated with a Jenkins CI/CD pipeline.

### Test Statistics
- **Total Test Cases**: 17
- **Test Categories**: 
  - Authentication (4 tests)
  - Product Browsing (3 tests)
  - Shopping Cart (5 tests)
  - Checkout (2 tests)
  - Admin Panel (1 test)
  - Navigation & UI (2 tests)

### Technology Stack
- **Framework**: Selenium 4.15.2
- **Language**: Python 3.11
- **Test Runner**: Pytest 7.4.3
- **Browser**: Google Chrome (Headless)
- **Reporting**: pytest-html
- **Containerization**: Docker
- **CI/CD**: Jenkins with GitHub integration

---

## 🏗️ Project Structure

```
tests/
├── Dockerfile                 # Multi-stage Docker build for test environment
├── conftest.py               # Pytest configuration and fixtures
├── pytest.ini                # Pytest settings
├── requirements.txt          # Python dependencies
├── .env.example              # Environment variables template
├── test_helpers.py           # Helper classes and utility functions
├── test_pages.py             # Page Object Model definitions
├── test_shopping_mart.py     # Main test cases
└── README.md                 # This file
```

---

## 📦 Dependencies

All dependencies are listed in `requirements.txt`:

```
selenium==4.15.2              # Selenium WebDriver
pytest==7.4.3                 # Test framework
pytest-html==4.1.1            # HTML report generation
webdriver-manager==4.0.1      # ChromeDriver management
requests==2.31.0              # HTTP library
python-dotenv==1.0.0          # Environment variable management
```

---

## 🚀 Getting Started

### Prerequisites
- Docker 20.10+
- Docker Compose 2.0+ (for local development)
- Python 3.11+ (for local development)
- Git

### Option 1: Run Tests in Docker (Recommended)

```bash
# Navigate to tests directory
cd tests

# Build Docker image
docker build -t shopping-mart-tests:latest .

# Run tests
docker run --rm \
  --network host \
  -v $(pwd)/reports:/app/reports \
  -e BASE_URL=http://localhost:5173 \
  -e API_BASE_URL=http://localhost:5000 \
  -e HEADLESS=true \
  shopping-mart-tests:latest
```

### Option 2: Run Tests Locally (Development)

```bash
# Clone repository
git clone https://github.com/your-username/your-repo.git
cd your-repo

# Create virtual environment
python3 -m venv venv
source venv/bin/activate  # On Windows: venv\Scripts\activate

# Install dependencies
pip install -r tests/requirements.txt

# Copy and configure environment
cp tests/.env.example tests/.env
# Edit tests/.env with your settings

# Run all tests
cd tests
pytest -v

# Run specific test category
pytest -v -m auth          # Authentication tests
pytest -v -m products      # Product tests
pytest -v -m cart          # Cart tests
pytest -v -m checkout      # Checkout tests
pytest -v -m smoke         # Smoke tests

# Generate HTML report
pytest -v --html=reports/test_report.html --self-contained-html
```

---

## 🧪 Test Cases Detail

### 1. Authentication Tests (test_auth_*)

| # | Test Name | Description | Status |
|---|-----------|-------------|--------|
| 1 | `test_user_registration_successful` | User can register with valid credentials | ✅ |
| 2 | `test_user_registration_with_existing_email` | Registration fails with duplicate email | ✅ |
| 3 | `test_user_login_successful` | User can login with correct credentials | ✅ |
| 4 | `test_user_login_with_invalid_credentials` | Login fails with invalid credentials | ✅ |

**Test Flow**:
1. Navigate to registration/login page
2. Enter credentials
3. Submit form
4. Verify success/error message
5. Check redirect to products or error display

**Expected Outcomes**:
- ✅ Valid registration: Success message + redirect to login
- ✅ Duplicate email: Error message displayed
- ✅ Valid login: Redirect to products page
- ✅ Invalid login: Error message + stay on login page

---

### 2. Product Browsing Tests (test_products_*)

| # | Test Name | Description | Status |
|---|-----------|-------------|--------|
| 5 | `test_products_page_loads_successfully` | Products page displays list of products | ✅ |
| 6 | `test_product_search_functionality` | Products can be searched and filtered | ✅ |
| 7 | `test_product_details_display` | Product details (name, price) are visible | ✅ |

**Test Flow**:
1. Navigate to products page
2. Verify products are loaded
3. Perform search/filter
4. Verify results update

**Expected Outcomes**:
- ✅ Products loaded with names and prices
- ✅ Search filters products correctly
- ✅ All product details visible

---

### 3. Shopping Cart Tests (test_*_to_cart, test_view_cart, etc.)

| # | Test Name | Description | Status |
|---|-----------|-------------|--------|
| 8 | `test_add_product_to_cart` | Add single product to cart | ✅ |
| 9 | `test_add_multiple_products_to_cart` | Add multiple products to cart | ✅ |
| 10 | `test_view_shopping_cart` | View cart contents | ✅ |
| 11 | `test_remove_item_from_cart` | Remove item from cart | ✅ |
| 12 | `test_update_item_quantity_in_cart` | Update product quantity | ✅ |

**Test Flow**:
1. Add products from products page
2. Navigate to cart
3. Verify items present
4. Update/remove items
5. Verify total updates

**Expected Outcomes**:
- ✅ Cart badge updates when adding items
- ✅ Cart page shows correct items
- ✅ Quantity changes reflect in total
- ✅ Remove items from cart successfully

---

### 4. Checkout Tests (test_checkout_*)

| # | Test Name | Description | Status |
|---|-----------|-------------|--------|
| 13 | `test_checkout_with_valid_details` | Place order with valid shipping info | ✅ |
| 14 | `test_checkout_from_empty_cart` | Prevent checkout from empty cart | ✅ |

**Test Flow**:
1. Add items to cart
2. Navigate to checkout
3. Fill shipping form
4. Place order
5. Verify success message

**Expected Outcomes**:
- ✅ Order placed successfully with confirmation
- ✅ Empty cart prevents checkout
- ✅ Order confirmation displays order details

---

### 5. Admin Panel Tests (test_admin_*)

| # | Test Name | Description | Status |
|---|-----------|-------------|--------|
| 15 | `test_admin_can_add_product` | Admin can create new product | ✅ |

**Test Flow**:
1. Navigate to admin dashboard
2. Click add product
3. Fill product details
4. Save
5. Verify success message

**Expected Outcomes**:
- ✅ Product saved successfully
- ✅ New product appears in list
- ✅ Success notification displayed

---

### 6. Navigation & UI Tests (test_navbar_*, test_user_logout)

| # | Test Name | Description | Status |
|---|-----------|-------------|--------|
| 16 | `test_navbar_navigation` | Navbar links work correctly | ✅ |
| 17 | `test_user_logout` | User can logout from any page | ✅ |

**Test Flow**:
1. Test various navbar links
2. Verify navigation
3. Test logout functionality

**Expected Outcomes**:
- ✅ All navigation links work
- ✅ Logout redirects to login
- ✅ Session cleared after logout

---

## 🏃 Running Specific Tests

```bash
# Run with markers
pytest -v -m smoke          # Smoke tests only
pytest -v -m auth          # Auth tests only
pytest -v -m products      # Product tests only
pytest -v -m cart          # Cart tests only
pytest -v -m checkout      # Checkout tests only
pytest -v -m admin         # Admin tests (requires admin login)

# Run specific test file
pytest -v tests/test_shopping_mart.py

# Run specific test class
pytest -v tests/test_shopping_mart.py::TestAuthentication

# Run specific test method
pytest -v tests/test_shopping_mart.py::TestAuthentication::test_user_login_successful

# Run with verbose output
pytest -vv

# Run with keyword matching
pytest -v -k "registration"

# Run with output to file
pytest -v > test_results.txt
```

---

## 📊 Test Reports

### HTML Report Generation

```bash
# Generate with all details
pytest -v --html=reports/test_report.html --self-contained-html

# View report
open reports/test_report.html  # macOS
xdg-open reports/test_report.html  # Linux
start reports/test_report.html  # Windows
```

### Report Contents
- ✅ Test summary (passed/failed/skipped)
- ✅ Individual test details
- ✅ Execution time
- ✅ Error messages and stack traces
- ✅ Browser console logs (if configured)

---

## 🐳 Docker Configuration

### Dockerfile Stages

**Stage 1: Builder**
- Install dependencies
- Install Chrome and ChromeDriver
- Copy Python dependencies

**Stage 2: Runtime**
- Lean image with runtime dependencies
- Copy pre-built Python packages
- Copy test code

### Building Docker Image

```bash
cd tests

# Build with tag
docker build -t shopping-mart-tests:v1.0 .

# Build without cache
docker build --no-cache -t shopping-mart-tests:latest .

# View build output
docker build -t shopping-mart-tests:latest . -v
```

### Running Tests in Container

```bash
# Basic run
docker run --rm \
  --network host \
  -v $(pwd)/reports:/app/reports \
  shopping-mart-tests:latest

# With environment variables
docker run --rm \
  --network host \
  -v $(pwd)/reports:/app/reports \
  -e BASE_URL=http://localhost:5173 \
  -e API_BASE_URL=http://localhost:5000 \
  -e HEADLESS=true \
  shopping-mart-tests:latest

# Interactive mode (debugging)
docker run -it --rm \
  --network host \
  -v $(pwd):/app \
  shopping-mart-tests:latest \
  /bin/bash

# With specific pytest options
docker run --rm \
  --network host \
  -v $(pwd)/reports:/app/reports \
  shopping-mart-tests:latest \
  pytest -v -k "auth" --html=reports/test_report.html
```

---

## 🔧 Configuration

### Environment Variables

Create a `.env` file in the `tests/` directory:

```bash
# Application URLs
BASE_URL=http://localhost:5173
API_BASE_URL=http://localhost:5000

# Test Configuration
HEADLESS=true          # Chrome headless mode
TEST_TIMEOUT=30        # Seconds per test

# Test Credentials (for pre-created users)
TEST_USER_EMAIL=testuser@example.com
TEST_USER_PASSWORD=TestPassword123!
TEST_ADMIN_EMAIL=admin@example.com
TEST_ADMIN_PASSWORD=AdminPassword123!
```

### pytest.ini Configuration

Key settings:
- **testpaths**: Where tests are located
- **python_files**: Test file naming pattern
- **markers**: Test categories (auth, products, cart, etc.)
- **timeout**: Test timeout (seconds)

---

## 🚨 Troubleshooting

### Tests Fail with Connection Error

```bash
# Issue: Cannot connect to application
# Solution 1: Verify application is running
curl http://localhost:5173  # Frontend
curl http://localhost:5000/health  # Backend

# Solution 2: Update BASE_URL in .env
BASE_URL=http://your-app-ip:5173

# Solution 3: Check Docker network
docker network ls
docker run --rm --network host shopping-mart-tests:latest
```

### Chrome/Headless Issues

```bash
# Issue: Chrome driver not found
# Solution: Rebuild Docker image
docker build --no-cache -t shopping-mart-tests:latest .

# Issue: Tests hang in headless mode
# Check: Ensure --no-sandbox and --disable-dev-shm-usage are set
# In conftest.py, verify Chrome options
```

### Report Generation Fails

```bash
# Issue: pytest-html not installed
pip install pytest-html

# Issue: Report directory doesn't exist
mkdir -p reports

# Issue: Permission denied
chmod -R 755 reports/
```

### Docker Build Fails

```bash
# Clear Docker cache
docker system prune -a

# Rebuild
docker build --no-cache -t shopping-mart-tests:latest .

# Check Dockerfile
docker build -t shopping-mart-tests:latest . --progress=plain
```

---

## 📈 Performance Tips

1. **Parallel Execution**: Configure pytest for parallel runs
   ```bash
   pip install pytest-xdist
   pytest -n auto  # Use all CPU cores
   ```

2. **Reduce Wait Times**: Adjust implicit waits in conftest.py
   ```python
   driver.implicitly_wait(5)  # Reduce from 10 seconds
   ```

3. **Headless Mode**: Always use headless in CI/CD
   ```bash
   HEADLESS=true pytest
   ```

4. **Docker Caching**: Reorder Dockerfile for better layer caching

---

## 🔐 Security Notes

- **Never commit**: Passwords, API keys, or tokens
- **Use .env**: Store sensitive data in .env (add to .gitignore)
- **GitHub Secrets**: Store credentials in GitHub Actions secrets
- **Jenkins Credentials**: Use Jenkins Credentials Store
- **ECR**: Push Docker images to private AWS ECR

---

## 📚 Documentation References

- [Selenium Documentation](https://www.selenium.dev/documentation/)
- [Pytest Documentation](https://docs.pytest.org/)
- [Docker Documentation](https://docs.docker.com/)
- [Jenkins Documentation](https://www.jenkins.io/doc/)
- [Page Object Model Pattern](https://www.selenium.dev/documentation/test_practices/encouraged/page_object_models/)

---

## 🤝 Contributing

To add new test cases:

1. Create test method in appropriate test class
2. Follow naming convention: `test_<feature>_<action>`
3. Add docstring explaining test
4. Use pytest.mark decorators
5. Update this README with test details

---

## 📞 Support

For issues or questions:
1. Check troubleshooting section above
2. Review test logs: `pytest -v --tb=short`
3. Check Jenkins logs on EC2
4. Review Selenium documentation
5. Contact instructor: Qasim Malik

---

## 📄 License

This test suite is part of the CSC483 DevOps assignment. Copyright © 2025.

---

**Last Updated**: December 2025
**Test Suite Version**: 1.0
**Status**: ✅ Ready for Deployment
