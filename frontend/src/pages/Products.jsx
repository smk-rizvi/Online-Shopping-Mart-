import { useState, useEffect } from 'react'
import api from '../services/api'
import ProductCard from '../components/ProductCard'
import CartSidebar from '../components/CartSidebar'
import { useNavigate, useSearchParams } from 'react-router-dom'
import { useAuth } from '../context/AuthContext'
import { useCart } from '../context/CartContext'

const Products = () => {
    const { user } = useAuth()
    const { addToCart, cartItems, isCartOpen, closeCart, updateQuantity, removeFromCart } = useCart()
    const [products, setProducts] = useState([])
    const [loading, setLoading] = useState(true)
    const [error, setError] = useState('')
    const [searchParams] = useSearchParams()
    const navigate = useNavigate()

    useEffect(() => {
        fetchProducts()
        const searchQuery = searchParams.get('search')
        if (searchQuery) {
            handleSearchFromUrl(searchQuery)
        }
    }, [searchParams])

    const fetchProducts = async () => {
        try {
            const response = await api.get('/products')
            setProducts(response.data)
            setLoading(false)
        } catch (err) {
            setError('Failed to load products')
            setLoading(false)
        }
    }

    const handleSearchFromUrl = async (query) => {
        try {
            const response = await api.get(`/products/search?q=${query}`)
            setProducts(response.data)
        } catch (err) {
            setError('Search failed')
        }
    }

    if (loading) {
        return (
            <div className="flex justify-center items-center min-h-screen">
                <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-yellow-400"></div>
            </div>
        )
    }

    return (
        <div className="min-h-screen bg-gray-50">
            <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
                <div className="mb-8">
                    <h1 className="text-4xl font-bold text-gray-900 mb-2">Our Products</h1>
                    <p className="text-gray-600">Discover our amazing collection</p>
                    {user?.role === 'admin' && (
                        <div className="mt-4 bg-blue-50 border border-blue-200 rounded-lg p-4">
                            <p className="text-blue-800 text-sm">
                                You're viewing as admin. Go to <button onClick={() => navigate('/admin')} className="font-semibold underline">Admin Dashboard</button> to manage products.
                            </p>
                        </div>
                    )}
                </div>

                {error && (
                    <div className="bg-red-50 border border-red-400 text-red-700 px-4 py-3 rounded-lg mb-6">
                        {error}
                    </div>
                )}

                {products.length === 0 ? (
                    <div className="text-center py-12">
                        <p className="text-gray-500 text-lg">No products found</p>
                    </div>
                ) : (
                    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4 gap-6">
                        {products.map((product) => (
                            <ProductCard
                                key={product.id}
                                product={product}
                                onAddToCart={user?.role === 'admin' ? null : addToCart}
                                isAdmin={user?.role === 'admin'}
                            />
                        ))}
                    </div>
                )}
            </div>

            {/* Cart Sidebar - Only show for non-admin users */}
            {user?.role !== 'admin' && (
                <CartSidebar
                    isOpen={isCartOpen}
                    onClose={closeCart}
                    cartItems={cartItems}
                    onUpdateQuantity={updateQuantity}
                    onRemoveItem={removeFromCart}
                />
            )}
        </div>
    )
}

export default Products
