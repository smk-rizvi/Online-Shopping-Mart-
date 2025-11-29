import { ShoppingCart } from 'lucide-react'
import { useState } from 'react'

const ProductCard = ({ product, onAddToCart, isAdmin = false }) => {
    const [isAdding, setIsAdding] = useState(false)

    const handleAddToCart = async () => {
        if (!onAddToCart) return
        setIsAdding(true)
        try {
            await onAddToCart(product)
        } finally {
            setIsAdding(false)
        }
    }

    return (
        <div className="bg-white rounded-lg shadow-md hover:shadow-xl transition-shadow duration-300 overflow-hidden group">
            {/* Product Image */}
            <div className="relative h-48 overflow-hidden bg-gray-100">
                <img
                    src={product.imageUrl || 'https://via.placeholder.com/400x300?text=No+Image'}
                    alt={product.name}
                    className="w-full h-full object-cover group-hover:scale-110 transition-transform duration-300"
                />
                {product.stock === 0 && (
                    <div className="absolute inset-0 bg-black bg-opacity-50 flex items-center justify-center">
                        <span className="text-white font-bold text-lg">Out of Stock</span>
                    </div>
                )}
            </div>

            {/* Product Details */}
            <div className="p-4">
                <h3 className="text-lg font-semibold text-gray-800 mb-2 line-clamp-2 h-14">
                    {product.name}
                </h3>

                <p className="text-sm text-gray-600 mb-3 line-clamp-2 h-10">
                    {product.description}
                </p>

                <div className="flex items-center justify-between mb-3">
                    <div>
                        <p className="text-2xl font-bold text-gray-900">
                            ${product.price.toFixed(2)}
                        </p>
                        <p className="text-xs text-gray-500">
                            {product.stock > 0 ? `${product.stock} in stock` : 'Out of stock'}
                        </p>
                    </div>
                </div>

                {/* Add to Cart Button - Only show for non-admin users */}
                {!isAdmin && (
                    <button
                        onClick={handleAddToCart}
                        disabled={product.stock === 0 || isAdding}
                        className={`w-full py-2.5 rounded-lg font-semibold text-gray-900 transition-colors duration-200 flex items-center justify-center space-x-2 ${product.stock === 0 || isAdding
                            ? 'bg-gray-300 cursor-not-allowed'
                            : 'bg-yellow-400 hover:bg-yellow-500'
                            }`}
                    >
                        <ShoppingCart className="h-5 w-5" />
                        <span>{isAdding ? 'Adding...' : 'Add to Cart'}</span>
                    </button>
                )}
            </div>
        </div>
    )
}

export default ProductCard
