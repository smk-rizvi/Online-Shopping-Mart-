"""
Page Object Models for the Shopping Mart Application.
Defines UI elements and interactions for each page.
"""
from selenium.webdriver.common.by import By
from test_helpers import PageObjectBase, WebDriverWaitHelper


class LoginPage(PageObjectBase):
    """Login page object model."""
    
    # Locators
    EMAIL_INPUT = (By.ID, "email")
    PASSWORD_INPUT = (By.ID, "password")
    LOGIN_BUTTON = (By.ID, "login-btn")
    ERROR_MESSAGE = (By.CLASS_NAME, "error-message")
    SIGNUP_LINK = (By.LINK_TEXT, "Sign Up")
    
    def login(self, email, password):
        """Perform login."""
        self.type_text(self.EMAIL_INPUT, email)
        self.type_text(self.PASSWORD_INPUT, password)
        self.click_element(self.LOGIN_BUTTON)
        self.wait_helper.wait_for_url(self.driver, "/products", timeout=10)
    
    def get_error_message(self):
        """Get error message from login page."""
        return self.get_text(self.ERROR_MESSAGE)
    
    def is_error_displayed(self):
        """Check if error message is displayed."""
        return self.is_element_visible(self.ERROR_MESSAGE)


class RegisterPage(PageObjectBase):
    """Register page object model."""
    
    # Locators
    USERNAME_INPUT = (By.ID, "username")
    EMAIL_INPUT = (By.ID, "email")
    PASSWORD_INPUT = (By.ID, "password")
    CONFIRM_PASSWORD_INPUT = (By.ID, "confirm-password")
    REGISTER_BUTTON = (By.ID, "register-btn")
    SUCCESS_MESSAGE = (By.CLASS_NAME, "success-message")
    ERROR_MESSAGE = (By.CLASS_NAME, "error-message")
    LOGIN_LINK = (By.LINK_TEXT, "Log In")
    
    def register(self, username, email, password, confirm_password=None):
        """Perform registration."""
        if confirm_password is None:
            confirm_password = password
        
        self.type_text(self.USERNAME_INPUT, username)
        self.type_text(self.EMAIL_INPUT, email)
        self.type_text(self.PASSWORD_INPUT, password)
        self.type_text(self.CONFIRM_PASSWORD_INPUT, confirm_password)
        self.click_element(self.REGISTER_BUTTON)
    
    def is_success_displayed(self):
        """Check if success message is displayed."""
        return self.is_element_visible(self.SUCCESS_MESSAGE)
    
    def is_error_displayed(self):
        """Check if error message is displayed."""
        return self.is_element_visible(self.ERROR_MESSAGE)


class ProductsPage(PageObjectBase):
    """Products/Home page object model."""
    
    # Locators
    PRODUCT_CARDS = (By.CLASS_NAME, "product-card")
    PRODUCT_NAME = (By.CLASS_NAME, "product-name")
    PRODUCT_PRICE = (By.CLASS_NAME, "product-price")
    ADD_TO_CART_BUTTON = (By.CLASS_NAME, "add-to-cart-btn")
    SEARCH_INPUT = (By.ID, "search-input")
    SEARCH_BUTTON = (By.ID, "search-btn")
    FILTER_CATEGORY = (By.ID, "filter-category")
    NAVBAR = (By.CLASS_NAME, "navbar")
    LOGOUT_BUTTON = (By.ID, "logout-btn")
    CART_BADGE = (By.CLASS_NAME, "cart-badge")
    CART_LINK = (By.LINK_TEXT, "Cart")
    
    def get_product_count(self):
        """Get number of products displayed."""
        return len(self.find_elements(self.PRODUCT_CARDS))
    
    def get_product_names(self):
        """Get list of product names."""
        products = self.find_elements(self.PRODUCT_NAME)
        return [p.text for p in products]
    
    def get_product_prices(self):
        """Get list of product prices."""
        prices = self.find_elements(self.PRODUCT_PRICE)
        return [p.text for p in prices]
    
    def add_product_to_cart_by_index(self, index):
        """Add product to cart by index."""
        buttons = self.find_elements(self.ADD_TO_CART_BUTTON)
        if index < len(buttons):
            buttons[index].click()
    
    def search_product(self, search_term):
        """Search for a product."""
        self.type_text(self.SEARCH_INPUT, search_term)
        self.click_element(self.SEARCH_BUTTON)
    
    def get_cart_badge_count(self):
        """Get cart item count from badge."""
        try:
            badge_text = self.get_text(self.CART_BADGE)
            return int(badge_text)
        except:
            return 0
    
    def click_cart(self):
        """Click on cart link."""
        self.click_element(self.CART_LINK)
    
    def logout(self):
        """Click logout button."""
        self.click_element(self.LOGOUT_BUTTON)


class CartPage(PageObjectBase):
    """Shopping cart page object model."""
    
    # Locators
    CART_ITEMS = (By.CLASS_NAME, "cart-item")
    ITEM_QUANTITY_INPUT = (By.CLASS_NAME, "quantity-input")
    UPDATE_QUANTITY_BUTTON = (By.CLASS_NAME, "update-btn")
    REMOVE_ITEM_BUTTON = (By.CLASS_NAME, "remove-btn")
    CART_TOTAL = (By.CLASS_NAME, "cart-total")
    CHECKOUT_BUTTON = (By.ID, "checkout-btn")
    EMPTY_CART_MESSAGE = (By.CLASS_NAME, "empty-cart-message")
    ITEM_NAME = (By.CLASS_NAME, "item-name")
    ITEM_PRICE = (By.CLASS_NAME, "item-price")
    
    def get_cart_item_count(self):
        """Get number of items in cart."""
        return len(self.find_elements(self.CART_ITEMS))
    
    def is_cart_empty(self):
        """Check if cart is empty."""
        return self.is_element_visible(self.EMPTY_CART_MESSAGE)
    
    def get_cart_total(self):
        """Get cart total price."""
        total_text = self.get_text(self.CART_TOTAL)
        # Extract numeric value from text like "$100.00"
        import re
        match = re.search(r'\d+\.?\d*', total_text)
        return float(match.group()) if match else 0.0
    
    def remove_item_by_index(self, index):
        """Remove item from cart by index."""
        buttons = self.find_elements(self.REMOVE_ITEM_BUTTON)
        if index < len(buttons):
            buttons[index].click()
    
    def update_quantity(self, index, new_quantity):
        """Update quantity of item by index."""
        inputs = self.find_elements(self.ITEM_QUANTITY_INPUT)
        if index < len(inputs):
            inputs[index].clear()
            inputs[index].send_keys(str(new_quantity))
            # Click update button for that item
            buttons = self.find_elements(self.UPDATE_QUANTITY_BUTTON)
            if index < len(buttons):
                buttons[index].click()
    
    def proceed_to_checkout(self):
        """Click checkout button."""
        self.click_element(self.CHECKOUT_BUTTON)


class CheckoutPage(PageObjectBase):
    """Checkout page object model."""
    
    # Locators
    FIRST_NAME_INPUT = (By.ID, "first-name")
    LAST_NAME_INPUT = (By.ID, "last-name")
    EMAIL_INPUT = (By.ID, "email")
    ADDRESS_INPUT = (By.ID, "address")
    CITY_INPUT = (By.ID, "city")
    POSTAL_CODE_INPUT = (By.ID, "postal-code")
    PLACE_ORDER_BUTTON = (By.ID, "place-order-btn")
    SUCCESS_MESSAGE = (By.CLASS_NAME, "order-success-message")
    ERROR_MESSAGE = (By.CLASS_NAME, "error-message")
    
    def fill_shipping_details(self, first_name, last_name, email, address, city, postal_code):
        """Fill shipping details form."""
        self.type_text(self.FIRST_NAME_INPUT, first_name)
        self.type_text(self.LAST_NAME_INPUT, last_name)
        self.type_text(self.EMAIL_INPUT, email)
        self.type_text(self.ADDRESS_INPUT, address)
        self.type_text(self.CITY_INPUT, city)
        self.type_text(self.POSTAL_CODE_INPUT, postal_code)
    
    def place_order(self):
        """Click place order button."""
        self.click_element(self.PLACE_ORDER_BUTTON)
    
    def is_order_success(self):
        """Check if order was placed successfully."""
        return self.is_element_visible(self.SUCCESS_MESSAGE)
    
    def get_success_message(self):
        """Get success message text."""
        return self.get_text(self.SUCCESS_MESSAGE)


class AdminDashboardPage(PageObjectBase):
    """Admin dashboard page object model."""
    
    # Locators
    ADD_PRODUCT_BUTTON = (By.ID, "add-product-btn")
    PRODUCT_NAME_INPUT = (By.ID, "product-name")
    PRODUCT_DESCRIPTION_INPUT = (By.ID, "product-description")
    PRODUCT_PRICE_INPUT = (By.ID, "product-price")
    PRODUCT_STOCK_INPUT = (By.ID, "product-stock")
    SAVE_PRODUCT_BUTTON = (By.ID, "save-product-btn")
    PRODUCT_TABLE = (By.ID, "products-table")
    EDIT_BUTTON = (By.CLASS_NAME, "edit-btn")
    DELETE_BUTTON = (By.CLASS_NAME, "delete-btn")
    SUCCESS_MESSAGE = (By.CLASS_NAME, "success-message")
    
    def add_new_product(self, name, description, price, stock):
        """Add a new product through admin panel."""
        self.click_element(self.ADD_PRODUCT_BUTTON)
        self.type_text(self.PRODUCT_NAME_INPUT, name)
        self.type_text(self.PRODUCT_DESCRIPTION_INPUT, description)
        self.type_text(self.PRODUCT_PRICE_INPUT, str(price))
        self.type_text(self.PRODUCT_STOCK_INPUT, str(stock))
        self.click_element(self.SAVE_PRODUCT_BUTTON)
    
    def is_product_saved_successfully(self):
        """Check if product was saved."""
        return self.is_element_visible(self.SUCCESS_MESSAGE)
    
    def get_product_table_rows(self):
        """Get product table rows."""
        table = self.find_element(self.PRODUCT_TABLE)
        return table.find_elements(By.TAG_NAME, "tr")


class NavbarHelper(PageObjectBase):
    """Helper for navbar interactions across pages."""
    
    NAVBAR = (By.CLASS_NAME, "navbar")
    HOME_LINK = (By.LINK_TEXT, "Home")
    PRODUCTS_LINK = (By.LINK_TEXT, "Products")
    CART_LINK = (By.LINK_TEXT, "Cart")
    ADMIN_LINK = (By.LINK_TEXT, "Admin")
    LOGOUT_LINK = (By.LINK_TEXT, "Logout")
    
    def click_home(self):
        """Navigate to home."""
        self.click_element(self.HOME_LINK)
    
    def click_products(self):
        """Navigate to products."""
        self.click_element(self.PRODUCTS_LINK)
    
    def click_cart(self):
        """Navigate to cart."""
        self.click_element(self.CART_LINK)
    
    def click_admin(self):
        """Navigate to admin dashboard."""
        self.click_element(self.ADMIN_LINK)
    
    def click_logout(self):
        """Logout user."""
        self.click_element(self.LOGOUT_LINK)
