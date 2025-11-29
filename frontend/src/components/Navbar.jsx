import { Link, useNavigate } from 'react-router-dom'
import { useAuth } from '../context/AuthContext'
import { useCart } from '../context/CartContext'
import { ShoppingCart, Search, User, LogOut, LayoutDashboard } from 'lucide-react'
import { useState } from 'react'

const Navbar = () => {
    const { user, logout } = useAuth()
    const { getCartCount, openCart } = useCart()
    const navigate = useNavigate()
    const [searchTerm, setSearchTerm] = useState('')
    const [showUserMenu, setShowUserMenu] = useState(false)

    const handleLogout = () => {
        logout()
        navigate('/login')
        setShowUserMenu(false)
    }

    const handleSearch = (e) => {
        e.preventDefault()
        if (searchTerm.trim()) {
            navigate(`/products?search=${searchTerm}`)
        }
    }

    return (
        <nav className="bg-gray-900 text-white shadow-lg sticky top-0 z-50">
            <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
                <div className="flex justify-between items-center h-16">
                    {/* Logo */}
                    <div className="flex items-center space-x-8">
                        <Link to="/" className="flex items-center space-x-2">
                            <ShoppingCart className="h-8 w-8 text-yellow-400" />
                            <span className="text-2xl font-bold text-white">ShopMart</span>
                        </Link>
                    </div>

                    {/* Search Bar - Center */}
                    <div className="hidden md:flex flex-1 max-w-md mx-8">
                        <form onSubmit={handleSearch} className="w-full">
                            <div className="relative">
                                <input
                                    type="text"
                                    placeholder="Search products..."
                                    value={searchTerm}
                                    onChange={(e) => setSearchTerm(e.target.value)}
                                    className="w-full px-4 py-2 pl-10 bg-gray-800 text-white rounded-lg focus:outline-none focus:ring-2 focus:ring-yellow-400 placeholder-gray-400"
                                />
                                <Search className="absolute left-3 top-2.5 h-5 w-5 text-gray-400" />
                            </div>
                        </form>
                    </div>

                    {/* Right Side - Cart & User */}
                    <div className="flex items-center space-x-4">
                        {user ? (
                            <>
                                {/* Cart Icon with Badge - Only for non-admin users */}
                                {user.role !== 'admin' && (
                                    <button onClick={openCart} className="relative hover:bg-gray-800 p-2 rounded-lg transition">
                                        <ShoppingCart className="h-6 w-6" />
                                        {getCartCount() > 0 && (
                                            <span className="absolute -top-1 -right-1 bg-yellow-400 text-gray-900 text-xs font-bold rounded-full h-5 w-5 flex items-center justify-center">
                                                {getCartCount()}
                                            </span>
                                        )}
                                    </button>
                                )}

                                {/* User Dropdown */}
                                <div className="relative">
                                    <button
                                        onClick={() => setShowUserMenu(!showUserMenu)}
                                        className="flex items-center space-x-2 hover:bg-gray-800 px-3 py-2 rounded-lg transition"
                                    >
                                        <User className="h-6 w-6" />
                                        <span className="hidden md:block text-sm font-medium">{user.username}</span>
                                    </button>

                                    {/* Dropdown Menu */}
                                    {showUserMenu && (
                                        <div className="absolute right-0 mt-2 w-48 bg-white rounded-lg shadow-lg py-1 text-gray-700">
                                            <div className="px-4 py-2 border-b border-gray-200">
                                                <p className="text-sm font-semibold">{user.username}</p>
                                                <p className="text-xs text-gray-500">{user.email}</p>
                                            </div>
                                            {user.role === 'admin' && (
                                                <Link
                                                    to="/admin"
                                                    onClick={() => setShowUserMenu(false)}
                                                    className="flex items-center space-x-2 px-4 py-2 hover:bg-gray-100 transition"
                                                >
                                                    <LayoutDashboard className="h-4 w-4" />
                                                    <span className="text-sm">Admin Dashboard</span>
                                                </Link>
                                            )}
                                            {user.role !== 'admin' && (
                                                <Link
                                                    to="/products"
                                                    onClick={() => setShowUserMenu(false)}
                                                    className="block px-4 py-2 text-sm hover:bg-gray-100 transition"
                                                >
                                                    View Products
                                                </Link>
                                            )}
                                            <button
                                                onClick={handleLogout}
                                                className="flex items-center space-x-2 w-full px-4 py-2 text-sm text-red-600 hover:bg-red-50 transition"
                                            >
                                                <LogOut className="h-4 w-4" />
                                                <span>Logout</span>
                                            </button>
                                        </div>
                                    )}
                                </div>
                            </>
                        ) : (
                            <div className="flex space-x-2">
                                <Link
                                    to="/login"
                                    className="px-4 py-2 text-sm font-medium text-white hover:bg-gray-800 rounded-lg transition"
                                >
                                    Login
                                </Link>
                                <Link
                                    to="/register"
                                    className="px-4 py-2 text-sm font-medium bg-yellow-400 text-gray-900 hover:bg-yellow-500 rounded-lg transition"
                                >
                                    Register
                                </Link>
                            </div>
                        )}
                    </div>
                </div>

                {/* Mobile Search */}
                <div className="md:hidden pb-3">
                    <form onSubmit={handleSearch}>
                        <div className="relative">
                            <input
                                type="text"
                                placeholder="Search products..."
                                value={searchTerm}
                                onChange={(e) => setSearchTerm(e.target.value)}
                                className="w-full px-4 py-2 pl-10 bg-gray-800 text-white rounded-lg focus:outline-none focus:ring-2 focus:ring-yellow-400 placeholder-gray-400"
                            />
                            <Search className="absolute left-3 top-2.5 h-5 w-5 text-gray-400" />
                        </div>
                    </form>
                </div>
            </div>
        </nav>
    )
}

export default Navbar