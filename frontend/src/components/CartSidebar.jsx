import { X, Plus, Minus, ShoppingBag } from 'lucide-react'
import { useNavigate } from 'react-router-dom'

const CartSidebar = ({ isOpen, onClose, cartItems, onUpdateQuantity, onRemoveItem }) => {
    const navigate = useNavigate()

    const calculateTotal = () => {
        return cartItems.reduce((total, item) => total + (item.price * item.quantity), 0)
    }

    const handleCheckout = () => {
        onClose()
        navigate('/checkout')
    }

    if (!isOpen) return null

    return (
        <>
            {/* Overlay */}
            <div
                className="fixed inset-0 bg-black bg-opacity-50 z-40 transition-opacity"
                onClick={onClose}
            />

            {/* Sidebar */}
            <div className="fixed right-0 top-0 h-full w-full sm:w-96 bg-white shadow-2xl z-50 transform transition-transform duration-300">
                {/* Header */}
                <div className="flex items-center justify-between p-4 border-b border-gray-200">
                    <div className="flex items-center space-x-2">
                        <ShoppingBag className="h-6 w-6 text-gray-700" />
                        <h2 className="text-xl font-bold text-gray-800">Shopping Cart</h2>
                    </div>
                    <button
                        onClick={onClose}
                        className="p-2 hover:bg-gray-100 rounded-full transition"
                    >
                        <X className="h-6 w-6 text-gray-600" />
                    </button>
                </div>

                {/* Cart Items */}
                <div className="flex-1 overflow-y-auto p-4 h-[calc(100vh-200px)]">
                    {cartItems.length === 0 ? (
                        <div className="flex flex-col items-center justify-center h-full text-gray-400">
                            <ShoppingBag className="h-24 w-24 mb-4" />
                            <p className="text-lg font-medium">Your cart is empty</p>
                            <p className="text-sm">Add some products to get started!</p>
                        </div>
                    ) : (
                        <div className="space-y-4">
                            {cartItems.map((item) => (
                                <div key={item.id} className="flex items-center space-x-4 p-3 bg-gray-50 rounded-lg">
                                    <img
                                        src={item.imageUrl || 'https://via.placeholder.com/80'}
                                        alt={item.name}
                                        className="w-20 h-20 object-cover rounded-md"
                                    />
                                    <div className="flex-1">
                                        <h3 className="font-semibold text-gray-800 line-clamp-1">
                                            {item.name}
                                        </h3>
                                        <p className="text-lg font-bold text-gray-900">
                                            ${item.price.toFixed(2)}
                                        </p>
                                        <div className="flex items-center space-x-3 mt-2">
                                            <button
                                                onClick={() => onUpdateQuantity(item.id, Math.max(1, item.quantity - 1))}
                                                className="p-1 bg-gray-200 hover:bg-gray-300 rounded transition"
                                            >
                                                <Minus className="h-4 w-4 text-gray-700" />
                                            </button>
                                            <span className="text-sm font-semibold w-8 text-center">
                                                {item.quantity}
                                            </span>
                                            <button
                                                onClick={() => onUpdateQuantity(item.id, item.quantity + 1)}
                                                className="p-1 bg-gray-200 hover:bg-gray-300 rounded transition"
                                            >
                                                <Plus className="h-4 w-4 text-gray-700" />
                                            </button>
                                            <button
                                                onClick={() => onRemoveItem(item.id)}
                                                className="ml-auto text-red-500 hover:text-red-700 text-sm font-medium"
                                            >
                                                Remove
                                            </button>
                                        </div>
                                    </div>
                                </div>
                            ))}
                        </div>
                    )}
                </div>

                {/* Footer */}
                {cartItems.length > 0 && (
                    <div className="absolute bottom-0 left-0 right-0 p-4 bg-white border-t border-gray-200">
                        <div className="flex justify-between items-center mb-4">
                            <span className="text-lg font-semibold text-gray-700">Total:</span>
                            <span className="text-2xl font-bold text-gray-900">
                                ${calculateTotal().toFixed(2)}
                            </span>
                        </div>
                        <button
                            onClick={handleCheckout}
                            className="w-full bg-yellow-400 hover:bg-yellow-500 text-gray-900 font-bold py-3 rounded-lg transition-colors duration-200"
                        >
                            Proceed to Checkout
                        </button>
                    </div>
                )}
            </div>
        </>
    )
}

export default CartSidebar
